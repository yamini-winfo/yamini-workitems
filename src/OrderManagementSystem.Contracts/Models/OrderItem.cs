namespace OrderManagementSystem.Contracts.Models
{
    using System.ComponentModel.DataAnnotations.Schema;
    public class OrderItem
    {
        [Column("id")]
        public int Id { get; set; }
        [Column("orderid")]
        public int OrderId { get; set; }
        [Column("productid")]
        public int ProductId { get; set; }
        [Column("quantity")]
        public int Quantity { get; set; }
        [Column("unitprice")]
        public decimal UnitPrice { get; set; }
    }
}