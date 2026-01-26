using MediatR;

namespace BookTodo.API.Infrastructure.BackgroundJobs
{
	// Use Quartz or smth like this
	public class ProcessOutboxMessagesJob
	{
		private readonly IMediator _mediator;

		public ProcessOutboxMessagesJob(IMediator mediator)
		{
			_mediator = mediator;
		}

		public void ExecuteAsync(CancellationToken stoppingToken)
		{
			// Retrive outbox messages from db
			// parse payload and create domainEvents

			// _mediator.Publish(domainEvent) for all events

			// Set ProcessedOn for outboxMessage
		}
	}
}
