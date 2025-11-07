namespace OrderManagementSystem.Contracts.Models
{
    using System.ComponentModel.DataAnnotations.Schema;
    public class Order
    {
        [Column("id")]
        public int Id { get; set; }
        [Column("customerid")]
        public int CustomerId { get; set; }
        [Column("orderdate")]
        public DateTime OrderDate { get; set; }
        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}