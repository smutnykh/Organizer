namespace Todo.API.Domain.Common
{
	public abstract record DomainEvent(Guid AggregateId, DateTime OccurredOn);
}
