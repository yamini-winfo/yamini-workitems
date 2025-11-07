namespace OrderManagementSystem.Contracts.Models
{
    using System.ComponentModel.DataAnnotations.Schema;
    public class Product
    {
        [Column("id")]
        public int Id { get; set; }
        [Column("name")]
        public string Name { get; set; } = string.Empty;
        [Column("description")]
        public string Description { get; set; } = string.Empty;
        [Column("price")]
        public decimal Price { get; set; }
    }
}