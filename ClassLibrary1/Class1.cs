using System.Collections.Generic;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace F001_ErrorMessage
{
    [Transaction(TransactionMode.Manual)]
    public class Class1 : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;
            ICollection<ElementId> ids = uidoc.Selection.GetElementIds();

            ElementId structuralColumnCatId = new ElementId(BuiltInCategory.OST_StructuralColumns);
            ElementId archColumnCatId = new ElementId(BuiltInCategory.OST_Columns);
            ElementId beamCatId = new ElementId(BuiltInCategory.OST_StructuralFraming);

            foreach (ElementId elemId in ids)
            {
                Element elem = doc.GetElement(elemId);
                if (elem?.Category == null) continue;

                ElementId catId = elem.Category.Id;
                if (catId == structuralColumnCatId ||
                    catId == archColumnCatId ||
                    catId == beamCatId)
                {
                    elements.Insert(elem);
                }
            }

            if (elements.IsEmpty)
            {
                Autodesk.Revit.UI.TaskDialog.Show("Thông báo", "Không có cột hoặc dầm nào được chọn.");
                return Result.Succeeded;
            }

            message = $"Tìm thấy {elements.Size} đối tượng cột/dầm. Vui lòng kiểm tra các phần tử được highlight.";
            return Result.Failed;
        }
    }
}