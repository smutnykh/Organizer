namespace Todo.API.Domain.Common
{
	public abstract class AggregateRoot
	{
		private readonly List<DomainEvent> _events = new();
		public IReadOnlyCollection<DomainEvent> Events => _events;

		protected void Raise(DomainEvent @event)
		{
			_events.Add(@event);
			Apply(@event);
		}

		protected abstract void Apply(DomainEvent @event);
		public void ClearEvents() => _events.Clear();
	}
}
