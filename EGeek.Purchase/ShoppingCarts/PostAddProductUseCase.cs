using EGeek.Catalog.Contract;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Security.Claims;

namespace EGeek.Purchase.ShoppingCarts
{
    [Authorize]
    internal static class PostAddProductUseCase
    {
        public static async Task<Ok> Action(
            PostAddProductsRequest request,
            ClaimsPrincipal principal,
            IShoppingCartRepository repository,
            IMediator mediator)
        {

            var query = new GetProductQuery(request.ProductId);
            var result = await mediator.Send(query);

            if(result == null)
                throw new ArgumentException("Product not found");

            if(request.Quantity > result.QuantityInStock)
                throw new ArgumentException("Insufficient stock");

            var email = principal.FindFirst(ClaimTypes.Email)?.Value;
            if (string.IsNullOrEmpty(email))
                throw new ArgumentException("Email is required");

            var cart = await repository.GetBy(email, Status.Pending) ?? new ShoopingCart(email);          

            if (cart.Id == 0)
                await repository.Save(cart);

            cart.AddItem(request.ProductId, result.Name, request.Quantity, result.Price);

            await repository.Commit();
            return TypedResults.Ok();


        }
    }
}
