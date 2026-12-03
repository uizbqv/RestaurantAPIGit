using RestaurantAPI.Dtos;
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
        public async Task<Order> CreateAsync(CreateOrderDto dto) 
        {
            if (dto.TotalPrice < 0)
            {
                throw new ArgumentException("Cena je menší než 0, musel bys zaplatit zákazníkovi a to nechceš.");
            }
            Order order = new Order
            {
                TableId = dto.TableId,
                CreatedAt = dto.CreatedAt,
                GuestCount = dto.GuestCount,
                Status = dto.Status,
                PaidAt = dto.PaidAt,
                TotalPrice = dto.TotalPrice
            };

            return await _repository.AddAsync(order);
        }
        public async Task<Order?> UpdateAsync(int id, UpdateOrderDto dto) 
        {
            Order order = new Order
            {
                TableId = dto.TableId,
                CreatedAt = dto.CreatedAt,
                GuestCount = dto.GuestCount,
                Status = dto.Status,
                PaidAt = dto.PaidAt,
                TotalPrice = dto.TotalPrice
            };
            return await _repository.UpdateAsync(id, order);
        }
        
    }
}
