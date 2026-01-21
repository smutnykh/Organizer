using System.ComponentModel.DataAnnotations;

namespace Todo.API.Infrastructure.Persistence.Outbox
{
	public sealed class OutboxMessage
	{
		[Key]
		public Guid Id { get; set; }

		[Required]
		public string Type { get; set; }

		[Required]
		public string Payload { get; set; }

		[Required]
		public DateTime OccurredOn { get; set; }

		public DateTime? ProcessedOn { get; set; }
	}
}
