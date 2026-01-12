using MediatR;
using RabbitMqCustomerService.API.Contracts.Publishers;
using RabbitMqCustomerService.API.Domain.Customer;
using RabbitMqCustomerService.API.Infrastructure.Messaging.RabbitMq;

namespace RabbitMqCustomerService.API.Application.Customers.Commands.UpdateCustomer
{
	public sealed class UpdateCustomerCommandHandler : IRequestHandler<UpdateCustomerCommand>
	{
		//private readonly OrdersDbContext _db;
		private readonly RabbitMqPublisher _publisher;

		public UpdateCustomerCommandHandler(
			//OrdersDbContext db,
			RabbitMqPublisher publisher
		)
		{
			//_db = db;
			_publisher = publisher;
		}

		public async Task Handle(UpdateCustomerCommand command, CancellationToken ct)
		{
			var customer = new Customer()
			{
				Id = command.Id,
				Street = command.Street,
				City = command.City,
				Country = command.Country
			};

			//_db.Customers.Update(customer);
			//await _db.SaveChangesAsync(ct);

			var integrationEvent = new CustomerUpdatedIntegrationEvent(customer.Id, customer.Street, customer.City, customer.Country);

			await _publisher.PublishAsync("customer.events", "customer.updated.*", integrationEvent);
		}
	}
}
