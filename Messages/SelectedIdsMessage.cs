namespace DockablePaneExample.Messages
{
    public class SelectedIdsMessage
    {
        public string Message { get; set; }
        public SelectedIdsMessage(string message)
        {
            Message = message;
        }
    }
}