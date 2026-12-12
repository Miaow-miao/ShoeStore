using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShoeStore.Models
{
    [Table("StoreRoles")]
    public class Role
    {
        [Key] public int RoleId { get; set; }
        [Required, StringLength(50)] public string Name { get; set; }
        public virtual ICollection<User> Users { get; set; }
        public Role() { Users = new HashSet<User>(); }
    }

    [Table("StoreUsers")]
    public class User
    {
        [Key] public int UserId { get; set; }
        [Required, StringLength(150)] public string FullName { get; set; }
        [Required, StringLength(100)] public string Login { get; set; }
        [Required, StringLength(100)] public string Password { get; set; }
        public int RoleId { get; set; }
        public virtual Role Role { get; set; }
    }

    [Table("StoreProducts")]
    public class Product
    {
        [Key, StringLength(20)] public string Article { get; set; }
        [Required, StringLength(100)] public string Name { get; set; }
        [Required, StringLength(20)] public string Unit { get; set; }
        public decimal Price { get; set; }
        [StringLength(100)] public string Supplier { get; set; }
        [StringLength(100)] public string Manufacturer { get; set; }
        [StringLength(100)] public string Category { get; set; }
        public decimal DiscountPercent { get; set; }
        [StringLength(1000)] public string Description { get; set; }
        [StringLength(500)] public string PhotoPath { get; set; }
        public virtual ICollection<ProductSize> Sizes { get; set; }
        public Product() { Sizes = new HashSet<ProductSize>(); }
        [NotMapped] public int StockQuantity
        {
            get { int total = 0; foreach (var size in Sizes) total += size.StockQuantity; return total; }
        }
        [NotMapped] public decimal DiscountedPrice { get { return Price * (100 - DiscountPercent) / 100; } }
        [NotMapped] public string AvailableSizes
        {
            get { var values = new List<string>(); foreach (var size in Sizes) if (size.StockQuantity > 0) values.Add(size.Size); return string.Join(", ", values); }
        }
    }

    [Table("StoreProductSizes")]
    public class ProductSize
    {
        [Key] public int ProductSizeId { get; set; }
        [Required, StringLength(20)] public string Article { get; set; }
        [Required, StringLength(10)] public string Size { get; set; }
        public int StockQuantity { get; set; }
        public virtual Product Product { get; set; }
    }

    [Table("StorePickupPoints")]
    public class PickupPoint
    {
        [Key] public int PickupPointId { get; set; }
        [Required, StringLength(250)] public string Address { get; set; }
        public virtual ICollection<Order> Orders { get; set; }
        public PickupPoint() { Orders = new HashSet<Order>(); }
    }

    [Table("StoreOrders")]
    public class Order
    {
        [Key] public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public int PickupPointId { get; set; }
        public int UserId { get; set; }
        [StringLength(20)] public string PickupCode { get; set; }
        [Required, StringLength(50)] public string Status { get; set; }
        public virtual PickupPoint PickupPoint { get; set; }
        public virtual User User { get; set; }
        public virtual ICollection<OrderItem> Items { get; set; }
        public Order() { Items = new HashSet<OrderItem>(); }
    }

    [Table("StoreOrderItems")]
    public class OrderItem
    {
        [Key] public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        [Required, StringLength(20)] public string Article { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public virtual Order Order { get; set; }
        public virtual Product Product { get; set; }
    }
}
