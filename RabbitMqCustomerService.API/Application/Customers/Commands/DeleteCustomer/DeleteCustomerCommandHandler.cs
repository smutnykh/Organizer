using MediatR;
using RabbitMqCustomerService.API.Contracts.Publishers;
using RabbitMqCustomerService.API.Domain.Customer;
using RabbitMqCustomerService.API.Infrastructure.Messaging.RabbitMq;

namespace RabbitMqCustomerService.API.Application.Customers.Commands.DeleteCustomer
{
	public sealed class DeleteCustomerCommandHandler : IRequestHandler<DeleteCustomerCommand>
	{
		//private readonly OrdersDbContext _db;
		private readonly RabbitMqPublisher _publisher;

		public DeleteCustomerCommandHandler(
			//OrdersDbContext db,
			RabbitMqPublisher publisher
		)
		{
			//_db = db;
			_publisher = publisher;
		}

		public async Task Handle(DeleteCustomerCommand command, CancellationToken ct)
		{
			var customer = new Customer()
			{
				Id = command.Id,
			};

			//_db.Customers.Delete(customer);
			//await _db.SaveChangesAsync(ct);

			var integrationEvent = new CustomerDeletedIntegrationEvent(customer.Id);

			// Question: is it ok to have queues and exchanges as magic strings?
			// It looks like making consts or appsettings is useless and overkill.
			// Because names are not fully descriptive and using right const same as using right magic string
			await _publisher.PublishAsync("customer.events", "customer.deleted.*", integrationEvent);
		}
	}
}
