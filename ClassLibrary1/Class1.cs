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
            Document doc = uidoc.Document;

            Transaction trans = new Transaction(doc);
            trans.Start("instance binding");

            FileStream fileStream = File.Create("D:\\ ShareParameter .txt");
            fileStream.Close();

            doc.Application.SharedParametersFilename = "D:\\ ShareParameter .txt";
            DefinitionFile defFile = doc.Application.OpenSharedParameterFile();
            bool bindResult = SetNewParameterToTypeWall(uidoc.Application, defFile);

            if (bindResult== true)
                MessageBox.Show("Successfully add the new parameter \"Note\" by instance binding!");
            trans.Commit();
            return Result.Succeeded;

        }
        public bool SetNewParameterToTypeWall(UIApplication app, DefinitionFile myDefinitionFile)
        {
            DefinitionGroups myGroups = myDefinitionFile.Groups;
            DefinitionGroup myGroup = myGroups.Create("Revit API Course");

            ExternalDefinitionCreationOptions Option = new ExternalDefinitionCreationOptions("Note", SpecTypeId.String.Text);
            Definition myDefinition_CompanyName = myGroup.Definitions.Create(Option);

            CategorySet myCategories = app.Application.Create.NewCategorySet();

            Category myCategory = Category.GetCategory(app.ActiveUIDocument.Document, BuiltInCategory.OST_Walls);
            myCategories.Insert(myCategory);

            InstanceBinding instanceBinding = app.Application.Create.NewInstanceBinding(myCategories);

            BindingMap bindingMap = app.ActiveUIDocument.Document.ParameterBindings;
            bool typeBindOK = bindingMap.Insert(myDefinition_CompanyName, instanceBinding, GroupTypeId.Text);
            return typeBindOK;



        }
    }
}
