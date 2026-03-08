using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Linq;
using System.Text;
using CommunityToolkit.Mvvm.Messaging;
using DockablePaneExample.Messages;

namespace DockablePaneExample
{
    [Autodesk.Revit.Attributes.Transaction(Autodesk.Revit.Attributes.TransactionMode.Manual)]
    public class SendMessageCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            var ids = commandData.Application.ActiveUIDocument.Selection.GetElementIds().ToArray();
            var builder = new StringBuilder("Выбранные элементы: ");
            for (var i = 0; i < ids.Length; i++)
            {
                builder.Append(ids[i]);
                if (i < ids.Length - 1)
                {
                    builder.Append(", ");
                }
            }
            StrongReferenceMessenger.Default.Send(new SelectedIdsMessage(builder.ToString()));
            return Result.Succeeded;
        }
    }
}
