using System.ComponentModel.DataAnnotations;

namespace BookTodo.API.Infrastructure.EventStore
{
	public sealed class StoredEvent
	{
		[Key]
		public Guid Id { get; set; }

		[Required]
		public Guid AggregateId { get; set; }

		[Required]
		public string Type { get; set; }

		[Required]
		public string Data { get; set; }

		[Required]
		public DateTime OccurredOn { get; set; }
	}
}
