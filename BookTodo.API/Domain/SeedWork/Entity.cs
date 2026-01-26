using MediatR;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookTodo.API.Domain.SeedWork
{
	public abstract class Entity
	{
		public Guid Id { get; set; }

		private List<INotification> _domainEvents;

		[NotMapped]
		public List<INotification> DomainEvents => _domainEvents;

		public void AddDomainEvent(INotification eventItem)
		{
			_domainEvents = _domainEvents ?? new List<INotification>();
			_domainEvents.Add(eventItem);
		}

		public void ClearDomainEvents()
		{
			_domainEvents.Clear();
		}
	}
}
