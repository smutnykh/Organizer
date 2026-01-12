using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RabbitMqCustomerService.API.Application.Customers.Commands.DeleteCustomer;
using RabbitMqCustomerService.API.Application.Customers.Commands.UpdateCustomer;

namespace RabbitMqCustomerService.API.Controllers
{
	[Route("[controller]")]
	[Authorize]
	[ApiController]
	public class CustomerController : ControllerBase
	{
		private readonly IMediator _mediator;

		public CustomerController(IMediator mediator)
		{
			_mediator = mediator;
		}

		// Note: we are not sending any data cause we dont care about it in our demo and only emulate save to db
		[HttpPut]
		[Route("update")]
		public async Task<IActionResult> UpdateCustomer()
		{
			var id = Guid.NewGuid();
			await _mediator.Send(new UpdateCustomerCommand(id, "random new street", "random new city", "random new country"));

			return Ok();
		}

		[HttpDelete]
		[Route("delete")]
		public async Task<IActionResult> DeleteCustomer()
		{
			var id = Guid.NewGuid();
			await _mediator.Send(new DeleteCustomerCommand(id));

			return Ok();
		}
	}
}
