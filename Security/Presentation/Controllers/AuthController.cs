using MediatR;
using Microsoft.AspNetCore.Mvc;
using Domain.Entities.Product;
using Aplicacion.Features.Product.Querys;

namespace Presentation.Controllers
{

    [ApiController]
    [Route("[controller]")]
    public class AuthController(IMediator mediator) : BaseController(mediator)
    {
        
         [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductEntity>>> Get()
        {
            var result = await Mediator.Send(new GetAllProductQuery());
            return Ok(result);
        }

    }
}