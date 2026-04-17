using System.ComponentModel.DataAnnotations;

namespace EGeek.Order.PurchaseOrders
{
    internal class ProductForShipping
    {        
        public int Id { get; private set; }

        [MaxLength(36)]
        public string ProductId { get; private set; }
        [MaxLength(128)]
        public string ProductName { get; private set; }
        public int Qunatity { get; private set; }

        private ProductForShipping() { }

        public ProductForShipping(string productId, string productName, int quantity)
        {
            ProductId = productId;
            ProductName = productName;
            Qunatity = quantity;
        }

    }
}
