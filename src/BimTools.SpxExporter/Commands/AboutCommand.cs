using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using BimTools.SpxExporter.Infrastructure;

namespace BimTools.SpxExporter.Commands
{
    [Transaction(TransactionMode.Manual)]
    public class AboutCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            try
            {
                TaskDialog dialog = new TaskDialog(AppPaths.DialogTitle);
                dialog.MainInstruction = "BIM TOOLS SPX Exporter 1.5.0 (Revit " + AppPaths.RevitYear + ")";
                dialog.MainContent =
                    "Batch export of Revit 2022 - 2027 models for SYNCHRO 4D." + Environment.NewLine + Environment.NewLine +
                    "Direct SPX export through the SYNCHRO 4D Revit exporter, plus element data CSV, model inspection and IFC." + Environment.NewLine +
                    Environment.NewLine +
                    "View preparation: detail level, display style, discipline, parts visibility, and graphic options." + Environment.NewLine +
                    Environment.NewLine +
                    "Settings and logs: %AppData%\\BimTools\\SpxExporter";
                dialog.Show();
                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return Result.Failed;
            }
        }
    }
}
