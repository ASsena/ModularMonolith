using EGeek.Catalog.Infra.Database;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Security.Claims;

namespace EGeek.Catalog.Products
{
    internal static class PatchPriceUseCase
    {
        [Authorize]
        public static async Task<Results<Ok, UnauthorizedHttpResult, NotFound>> Action(
            string id,
            PacthPriceRequest request,
            ClaimsPrincipal principal,
            ICatalogRepository repository,
            RoleValidator roleValidator)
         {

            if(!await roleValidator.Validate(principal))
                return TypedResults.Unauthorized();

            var product = await repository.GetProductById(id);
            
            if (product is null)
                return TypedResults.NotFound();

            var email = principal.FindFirst(ClaimTypes.Email)?.Value;

            product.ChangePrice(request.Price, email);
            
            await repository.Commit();

            Console.WriteLine("Novo preço: " + product.Price);

            return TypedResults.Ok();
        }
    }
}
