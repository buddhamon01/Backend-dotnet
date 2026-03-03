public class Product
{
    public int id { get; set; }
    public string name { get; set; }
    public string? description { get; set; }
    public decimal price { get; set; }
    public int stock_quantity { get; set; }
    public string? sku { get; set; }
    public bool is_active { get; set; } = true;
    public DateTime created_at { get; set; }
    public DateTime? updated_at { get; set; }
}