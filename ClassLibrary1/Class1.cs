using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Mechanical;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;

namespace ClassLibrary1

{
    [Autodesk.Revit.Attributes.Transaction(Autodesk.Revit.Attributes.TransactionMode.Manual)]
    public class Class1 : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            ICollection<ElementId> ids = uidoc.Selection.GetElementIds();
            Document doc = uidoc.Document;

            string modelPath = doc.PathName;
            if (string.IsNullOrEmpty(modelPath))
            {
                MessageBox.Show("Vui lòng lưu file Revit (.rvt) trước khi xuất dữ liệu!");
                return Result.Cancelled;
            }

            string outputPath = modelPath.Replace(doc.Title + ".rvt", "Result_Column.txt");

            using (StreamWriter sw = new StreamWriter(outputPath))
            {
                sw.WriteLine("ElementId\tb (mm)\th (mm)\tVolume (m3)\tLength (mm)");

                foreach (ElementId elemId in ids)
                {
                    Element elem = doc.GetElement(elemId);
                    FamilyInstance column = elem as FamilyInstance;

                    // Lọc đối tượng Cột kết cấu (Structural Columns) hoặc Cột kiến trúc (Columns)
                    if (column != null && column.Category != null &&
                        (column.Category.Id == new ElementId(BuiltInCategory.OST_StructuralColumns) ||
                         column.Category.Id == new ElementId(BuiltInCategory.OST_Columns)))
                    {
                        double b = findDimension(column, doc, "b", "Width");
                        double h = findDimension(column, doc, "h", "Depth");
                        double volume = findVolume(column);
                        double length = findLength(column);

                        sw.WriteLine($"{column.Id}\t{b:F0}\t{h:F0}\t{volume:F3}\t{length:F0}");
                    }
                }
            }

            MessageBox.Show("Đã lưu file dữ liệu của cột thành công!");
            return Result.Succeeded;
        }

        // Lấy kích thước b hoặc h (nằm trong Type Parameter) và đổi từ feet sang mm
        private double findDimension(FamilyInstance column, Document doc, string paramName, string fallbackName)
        {
            ElementType columnType = doc.GetElement(column.GetTypeId()) as ElementType;
            Parameter param = columnType?.LookupParameter(paramName) ?? columnType?.LookupParameter(fallbackName);

            // Dự phòng nếu Family tạo b, h là Instance Parameter
            if (param == null)
            {
                param = column.LookupParameter(paramName) ?? column.LookupParameter(fallbackName);
            }

            if (param != null && param.HasValue)
            {
                return param.AsDouble() * 304.8; // Đổi feet -> mm
            }
            return 0.0;
        }

        // Lấy thể tích V và đổi từ cubic feet (ft³) sang m³
        private double findVolume(Element elem)
        {
            Parameter param = elem.get_Parameter(BuiltInParameter.HOST_VOLUME_COMPUTED) ?? elem.LookupParameter("Volume");
            if (param != null && param.HasValue)
            {
                return param.AsDouble() * 0.0283168466; // Đổi ft³ -> m³
            }
            return 0.0;
        }

        // Lấy chiều cao/dài của cột và đổi từ feet sang mm
        private double findLength(Element elem)
        {
            Parameter param = elem.get_Parameter(BuiltInParameter.INSTANCE_LENGTH_PARAM) ?? elem.LookupParameter("Length");
            if (param != null && param.HasValue)
            {
                return param.AsDouble() * 304.8; // Đổi feet -> mm
            }

            // Dự phòng nếu Family cột không có tham số Length: lấy chiều cao qua BoundingBox
            BoundingBoxXYZ bbox = elem.get_BoundingBox(null);
            if (bbox != null)
            {
                return (bbox.Max.Z - bbox.Min.Z) * 304.8;
            }
            return 0.0;
        }
    }
}

