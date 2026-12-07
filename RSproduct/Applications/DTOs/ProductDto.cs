namespace RSproduct.Applications.DTOs
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Price { get; set; }
        public int CategoryId { get; set; }
    }
}
