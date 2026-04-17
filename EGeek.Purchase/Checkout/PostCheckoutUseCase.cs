using EGeek.Catalog.Contract;
using EGeek.Order.Contract;
using EGeek.Purchase.Infra.Database;
using EGeek.Purchase.ShoppingCarts;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Security.Claims;
using System.Text;

namespace EGeek.Purchase.Checkout
{
    public static partial class PostCheckoutUseCase
    {
        internal static async Task<Ok<PostCheckouResponse>> Action(
            PostCheckouRequest request,
            ClaimsPrincipal principal,
            IShoppingCartRepository repository,
            IShippingCost shippingCost,
            IPayment payment,
            IMediator mediator)
        {
            var email = principal.FindFirst(ClaimTypes.Email)?.Value;
            if (string.IsNullOrEmpty(email))
                throw new ArgumentException("Email is required.");


            var cart = await repository.GetBy(email, Status.Pending);

            if (cart == null || cart.Id == 0)
                throw new ArgumentException("Client does not have a shopping cart.");

            var response = new GetShoppingCartResponse(cart);

            var products = await GetProductsfromCatalog(mediator, cart);
            var cost = await shippingCost.GetCost(products, request.ZipCode);
            var total = response.Total + cost;


            var (approved, reason) = await payment.Process(total, request.CardNumber, request.CardholderName, request.ExpirationDate, request.Cvv);

            if (!approved)
                return TypedResults.Ok(new PostCheckouResponse(approved, reason));

            await RemoveProductFromStock(mediator, cart);
            await CreateOrder(mediator, cart, request.ZipCode);


            cart.Finish();

            await repository.Commit();

            return TypedResults.Ok(new PostCheckouResponse(true, reason));

        }

        private static async Task RemoveProductFromStock(IMediator mediator, ShoopingCart cart)
        {
            foreach (var item in cart.Items)
            {
                var command = new RemoveProductFromStockCommand(item.ProductId, item.Quantity, cart.Id);
                await mediator.Send(command);
            }
        }
        private static async Task CreateOrder(IMediator mediator, ShoopingCart cart, string zipCode)
        {
            var orderProducts = new List<OrderProduct>();
            foreach (var item in cart.Items)
            {
               orderProducts.Add(new OrderProduct(item.ProductId,item.ProductName, item.Quantity));
            }
            var command = new CreateOrderCommand(cart.Email, zipCode, orderProducts);
            await mediator.Send(command);
        }

        private static async Task<List<GetProductResponse>> GetProductsfromCatalog(IMediator mediator, ShoopingCart cart)
        {
            List<GetProductResponse> products = new List<GetProductResponse>();

            foreach (var item in cart.Items)
            {
                var query = new GetProductQuery(item.ProductId);
                var product = await mediator.Send(query);
                if (product == null)
                    throw new ArgumentException($"Product with id {item.ProductId} not found");
                products.Add(product);
            }

            return products;
        }
    }
}
