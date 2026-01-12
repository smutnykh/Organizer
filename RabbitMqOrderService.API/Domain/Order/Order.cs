namespace RabbitMqOrderService.API.Domain.Order
{
	public class Order
	{
		public Guid Id { get; set; }
		public string Name { get; set; }
		public int Amount { get; set; }
	}
}
