using RestaurantAPI.Entities;
using RestaurantAPI.Repositories;

namespace RestaurantAPI.Services
{
    public class OrderService
    {
        private readonly IOrderRepository? _repository;

        public OrderService(IOrderRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Order>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }
        public async Task<Order?> GetByID(int id)
        {
            if (id <= 0)
            {
                return null;
            }
            return await _repository.GetByIDAsync(id);
        }
        public async Task<bool> DeleteAsync(int id) 
        {
            if (id <= 0)
            {
                return false;
            }
            return await _repository.DeleteAsync(id);
        }
        public async Task<Order> CreateAsync(Order order) 
        {
            return await _repository.AddAsync(order);
        }
    }
}
