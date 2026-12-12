namespace AidAmena.BLL.DTOs
{
    public class UsedMaterialDto
    {
        public int ServiceRequestId { get; set; }
        public int MaterialNo { get; set; }
        public string Name { get; set; } = null!;
        public decimal Cost { get; set; }
        public int Quantity { get; set; }
        public decimal TotalCost => Cost * Quantity;
    }
}
