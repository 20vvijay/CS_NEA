namespace ProcurementAssistant.CommonModels
{
    public class ErrorViewModel
    {
        public int StatusCode { get; set; } = 500;
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);

        public string Title => StatusCode switch
        {
            400 => "That request was not valid",
            403 => "You do not have access to this page",
            404 => "Page not found",
            _ => "Something went wrong"
        };

        public string Message => StatusCode switch
        {
            400 => "Go back, check what you entered and try again. If the page had been open for a long time, reload it first.",
            403 => "Ask an administrator if you think you should be able to see it.",
            404 => "It may have been removed, or the address may be wrong.",
            _ => "The problem is on our side. Try again in a few minutes."
        };
    }
}
