namespace InventoryApp.Models
{
    public class Product
    {
        public int Id { get; set; }          // 主キー
        public string Name { get; set; } = ""; // 商品名
        public int Quantity { get; set; }     // 在庫数
        public decimal Price { get; set; }    // 単価
    }
}
