namespace VehicleManagement.Models
{
    public class Vehicle
    {
        public int Id { get; set; }
        public string Brand { get; set; } = string.Empty;
        public string ModelName { get; set; } = string.Empty;
        public int ManufacturingYear { get; set; }
        public decimal Price { get; set; }
    }
}
