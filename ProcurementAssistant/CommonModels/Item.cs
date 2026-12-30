namespace ProcurementAssistant.CommonModels
{
    public class Item
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Brand { get; set; }
        public ItemType? Type { get; set; }
        public ItemCategory? Category { get; set; }
        public IReadOnlyCollection<Supplier> Suppliers { get; set; }
        public DateOnly? BestBeforeDate { get; set; }
        public DateOnly? ExpiryDate { get; set; }

        // e.g. a 500 g pack has ValueOfMeasure 500 and UnitOfMeasure "g".
        public decimal ValueOfMeasure { get; set; }
        public string? UnitOfMeasure { get; set; }
        public decimal Price { get; set; }

        // public int Quantity {get; set; }

        // Calculated, so it can never disagree with Price. Null when there is no measure to divide by.
        public decimal? PricePerUnitOfMeasure => ValueOfMeasure > 0 ? Price / ValueOfMeasure : null;

        // Everything needed to tell similar items apart, e.g. "Milk - Cravendale - 2 l (ID 4)".
        public string Description
        {
            get
            {
                string brand = string.IsNullOrEmpty(Brand) ? "" : $" - {Brand}";
                return $"{Name}{brand} - {ValueOfMeasure:0.###} {UnitOfMeasure} (ID {Id})";
            }
        }
    }
}
