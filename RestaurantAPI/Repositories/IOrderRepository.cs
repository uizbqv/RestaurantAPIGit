using RestaurantAPI.Entities;

namespace RestaurantAPI.Repositories
{
    public interface IOrderRepository
    {
        Task<List<Order>> GetAllAsync();
        Task<Order?> GetByIDAsync(int id);
        Task<bool> DeleteAsync(int id);
        Task<Order> AddAsync(Order order);
        Task<Order> UpdateAsync(int id, Order order);
    }
}
