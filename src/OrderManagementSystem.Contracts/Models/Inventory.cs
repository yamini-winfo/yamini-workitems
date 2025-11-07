namespace OrderManagementSystem.Contracts.Models
{
    using System.ComponentModel.DataAnnotations.Schema;
    public class Inventory
    {
        [Column("id")]
        public int Id { get; set; }
        [Column("productid")]
        public int ProductId { get; set; }
        [Column("quantity")]
        public int Quantity { get; set; }
    }
}