
using MediatR;
using Microsoft.AspNetCore.Mvc;
using SmeMs.Application.Commands.Products;

namespace SmeMs.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IMediator _mediator;
     
        public ProductController(IMediator mediator)
        => _mediator = mediator;
        
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProductCommand command,CancellationToken cancellationToken)
        {
            var id = await _mediator.Send(command, cancellationToken);
            return CreatedAtAction(nameof (Create) , new {id},new {id});
        }
        
    }
}
