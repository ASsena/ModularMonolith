using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EGeek.Order.PurchaseOrders
{

    internal class PurchaseOrder
    {

        public int Id { get; private set; }
        public DateTime CreatedAt { get; private set; }
        [MaxLength(128)]
        public string PurchaserEmail { get; private set; }
        public OrderStatus Status { get; set; }
        [MaxLength(32)]
        public string ZipCodeShipping { get; private set; }
        public List<ProductForShipping> Products { get; private set; } = new List<ProductForShipping>();

        public PurchaseOrder(string purchaseEmail, string requestZipCodeShipping)
        {
            PurchaserEmail = purchaseEmail;
            ZipCodeShipping = requestZipCodeShipping;
            CreatedAt = DateTime.UtcNow;
            Status = OrderStatus.InProgress;
        }

        internal PurchaseOrder() { }

        internal void Add(string productId, string productName, int quantity)
        {
            var product = new ProductForShipping(productId, productName, quantity);
            Products.Add(product);
        }
    }
}
