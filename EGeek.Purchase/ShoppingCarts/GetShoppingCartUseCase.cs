using EGeek.Purchase.Infra.Database;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EGeek.Purchase.ShoppingCarts
{
    [Authorize]
    internal class GetShoppingCartUseCase
    {
        public static async Task<Results<Ok<GetShoppingCartResponse>, NotFound>> Action(
            ClaimsPrincipal principal,
            IShoppingCartRepository repository)
        {
            var email = principal.FindFirst(ClaimTypes.Email)?.Value;
            if (string.IsNullOrEmpty(email))
                throw new ArgumentException("Email is required");

            var cart = await repository.GetBy(email, Status.Pending);

            if(cart == null || cart.Id == 0)
                return TypedResults.NotFound();

            var response = new GetShoppingCartResponse(cart);            

            return TypedResults.Ok(response);
        }
    }
}
