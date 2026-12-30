namespace ProcurementAssistant.CommonModels
{
    public record Address
    {
        public string? FirstLine { get; set; }
        public string? SecondLine { get; set; }
        public string? ThirdLine { get; set; }
        public string? Postcode { get; set; }
        public string? Country { get; set; }
    }
}
