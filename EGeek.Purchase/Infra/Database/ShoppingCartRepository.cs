using EGeek.Purchase.ShoppingCarts;
using Microsoft.EntityFrameworkCore;

namespace EGeek.Purchase.Infra.Database
{
    internal class ShoppingCartRepository(PurchaseDbContext context) : IShoppingCartRepository
    {
        public async Task Commit()
        {
            await context.SaveChangesAsync();
        }

        public async Task<ShoopingCart?> GetBy(string email, Status status)
        {
            return await context.ShoppingCarts
                .Include(x => x.Items)
                .FirstOrDefaultAsync(x => x.Email == email && x.Status == status);                
        }

        public async Task Save(ShoopingCart shoppingCart)
        {
            await context.ShoppingCarts.AddAsync(shoppingCart);
        }
    }
}
