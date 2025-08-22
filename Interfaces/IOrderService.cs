using System.Threading.Tasks;

namespace FixoraBackend.Interfaces
{
    public interface IOrderService
    {
        Task<Order> CreateOrderAsync(System.Guid userId, string type, double price);
        Task<bool> CompleteOrderAsync(System.Guid orderId);
        Task<bool> CompleteOrderAsync(int orderId);
    }
}
