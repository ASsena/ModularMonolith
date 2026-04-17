using EGeek.Catalog.Contract;
using EGeek.Purchase.Infra.Database;
using EGeek.Purchase.ShoppingCarts;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EGeek.Purchase.Checkout
{

    internal record GetShippingCostResponse(decimal ShippingCost);
    internal static class GetShippingCostUseCase
    {
        [Authorize]
        public static async Task<Ok<GetShippingCostResponse>> Action(
            [FromRoute] string zipCode,
            ClaimsPrincipal principal,
            IShoppingCartRepository repository,
            IShippingCost shippingCost,
            IMediator mediator)
        {
            var email = principal.FindFirst(ClaimTypes.Email)?.Value;
            if (string.IsNullOrEmpty(email))
                throw new ArgumentException("Email is required");
            var cart = await repository.GetBy(email, Status.Pending);

            if (cart == null || cart.Id == 0)
                throw new ArgumentException("Client does not have a shopping cart.");
            
            var products = new List<GetProductResponse>();
            
            foreach (var item in cart.Items)
            {
                var query = new GetProductQuery(item.ProductId);
                var product = await mediator.Send(query);
                if (product == null)
                    throw new ArgumentException($"Product with id {item.ProductId} not found");
                products.Add(product);
            }
            var cost =  await shippingCost.GetCost(products, zipCode);
            
            return TypedResults.Ok(new GetShippingCostResponse(cost));

        }
    }
}
