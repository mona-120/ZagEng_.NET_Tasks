using System;
using System.Collections.Generic;
using System.Text;

namespace ShopEasy.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public string SKU { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int CategoryId { get; set; }
        public bool IsActive { get; set; }
        public string DisplayName { get; set; }
        public virtual Category Category { get; set; }
        public  virtual List<OrderItem> OrderItems { get; set; }
        public virtual List<Tag> Tags { get; set; }
        public virtual ProductImage ProductImage { get; set; }
        public virtual List<ProductTag> productTags { get; set; }
        public virtual List<Review> Reviews { get; set; }
 
    }
}
