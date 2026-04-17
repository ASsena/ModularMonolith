using System.ComponentModel.DataAnnotations;

namespace EGeek.Purchase.ShoppingCarts
{
    internal enum Status
    {
        Pending,
        Finished,
    }

    internal class ShoopingCart 
    {
        public int Id { get; private set; }
        [MaxLength(128)]
        public string Email { get; private set; }
        public decimal Total { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public List<Item> Items { get; private set; } = [];
        public Status Status { get; private set; }  

        public ShoopingCart(string email)
        {
            if(string.IsNullOrEmpty(email))
                throw new ArgumentException("Email is required");
            
            Email = email;
            Status = Status.Pending;
        }

        public void AddItem(string productId, string productName, int quantity, decimal price)
        {

         if(Items.Any(i => i.ProductId == productId))
                throw new ArgumentException("Item already exists in the cart");

            var item = new Item(productId, productName, quantity, price);
            Items.Add(item);
            Total += item.PriceTotal;
        }

        public void Finish()
        {
            Status = Status.Finished;
        }
    }
}
