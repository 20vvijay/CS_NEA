namespace ProcurementAssistant.CommonModels
{
    public class Item
    {
        public int Id { get; set; }

        public string? Name { get; set; }
        public string? Brand { get; set; }
        public ItemCategory? Category { get; set; }

        // e.g. a 500 g pack has ValueOfMeasure 500 and UnitOfMeasure "g".
        public decimal ValueOfMeasure { get; set; }
        public string? UnitOfMeasure { get; set; }
        public decimal Price { get; set; }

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
