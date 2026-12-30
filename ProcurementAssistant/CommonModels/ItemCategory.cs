namespace ProcurementAssistant.CommonModels
{
    public record ItemCategory
    {
        public string? Name { get; set; }
    }
}

// Item Category is what general category the item belongs to, eg. Fruit
// Currently used for the dropdown menus for selecting items