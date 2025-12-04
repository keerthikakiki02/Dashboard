using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Dashconnect.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string Email { get; set; } 

        public ICollection<Sale> Sales { get; set; }
    }

    public class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string Category { get; set; }
        public decimal UnitPrice { get; set; }

        public ICollection<Sale> Sales { get; set; }
    }

    public class Sale
    {
        public int SaleId { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; }

        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

        public DateTime SaleDate { get; set; }
        public int Quantity { get; set; }

    
        [NotMapped]
        public decimal TotalAmount => Quantity * Product.UnitPrice;

        [NotMapped]
        public string Label { get; set; }

        [NotMapped]
        public string Category => Product?.Category;
    }

}
