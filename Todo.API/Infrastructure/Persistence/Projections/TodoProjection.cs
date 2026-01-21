using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Todo.API.Infrastructure.Persistence.Projections
{
	[Table("Todos")]
	public sealed class TodoProjection
	{
		[Key]
		public Guid Id { get; set; }

		[Required]
		public string Title { get; set; }

		[Required]
		public bool IsCompleted { get; set; }
	}
}
