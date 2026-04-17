using EGeek.Id.Contract;
using MediatR;
using System.Security.Claims;

namespace EGeek.Catalog
{
    internal class RoleValidator(IMediator mediator)
    {
        public async Task<bool> Validate(ClaimsPrincipal principal)
        {
            var email = principal.FindFirst(ClaimTypes.Email)?.Value;
            if (email == null)
                return false;
          
            var query = new GetUserQuery(email);
            var result = await mediator.Send(query);

            return result.Role == "catalog";
       
        }
    }
}
