using MediatR;
using Microsoft.AspNetCore.Mvc;
using Domain.Entities.Product;
using Aplicacion.Features.Product.Querys;
using Application.Features.Product.DTOs;
using Application.Features.Product.Commands.CreateProduct;

namespace Presentation.Controllers
{

    [ApiController]
    [Route("[controller]")]
    public class ProductController(IMediator mediator) : BaseController(mediator)
    {
        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductEntity>>> Get()
        {
            var result = await Mediator.Send(new GetAllProductQuery());
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult> Post([FromBody] CreateProductDto dto)
        {

            var command = new CreateProductCommand
                {
                    NameProduct = dto.NameProduct,
                    Price = dto.Price
                };

            var result = await Mediator.Send(command);
            return Ok(result);
        }

    }
}