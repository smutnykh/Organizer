using MediatR;
using Microsoft.AspNetCore.Mvc;
using RabbitMqOrderService.API.Application.Orders.Commands.CreateOrder;
using RabbitMqOrderService.API.Application.Orders.Commands.DeleteOrder;
using RabbitMqOrderService.API.Application.Orders.Commands.UpdateOrder;

namespace RabbitMqOrderService.API.Controllers
{
	[Route("[controller]")]
	[ApiController]
	public class OrderController : ControllerBase
	{
		private readonly IMediator _mediator;

		public OrderController(IMediator mediator)
		{
			_mediator = mediator;
		}

		// Note: we are not sending any data cause we dont care about it in our demo and only emulate save to db
		[HttpPost]
		[Route("create")]
		public async Task<IActionResult> CreateOrder()
		{
			var id = Guid.NewGuid();
			var amount = new Random().Next(0, 100);
			await _mediator.Send(new CreateOrderCommand(id, "random order name", amount));

			return Ok();
		}

		[HttpPut]
		[Route("update")]
		public async Task<IActionResult> UpdateOrder()
		{
			var id = Guid.NewGuid();
			await _mediator.Send(new UpdateOrderCommand(id, "random order new name"));

			return Ok();
		}

		[HttpDelete]
		[Route("delete")]
		public async Task<IActionResult> DeleteOrder()
		{
			var id = Guid.NewGuid();
			await _mediator.Send(new DeleteOrderCommand(id));

			return Ok();
		}
	}
}
