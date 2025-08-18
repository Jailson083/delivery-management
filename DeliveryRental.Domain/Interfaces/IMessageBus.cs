namespace DeliveryRental.Domain.Interfaces
{
    public interface IMessageBus
    {
        Task PublishAsync(string topic, object data);
    }
}
