using RestaurantAPI.Entities;

namespace RestaurantAPI.Repositories
{
    public class InMemoryOrderRepository : IOrderRepository
    {
        private static readonly List<Order> _orders = new List<Order>
        {
            new Order{Id = 1, TableId = 2, CreatedAt = new DateTime(2026, 11, 19, 12, 42, 0), GuestCount = 2, Status = "open", PaidAt = null, TotalPrice = 2.54 },
            new Order{Id = 2, TableId = 5, CreatedAt = new DateTime(2026, 11, 19, 13, 2, 0), GuestCount = 6, Status = "open", PaidAt = null, TotalPrice = 2.54 }
        };
        public Task<List<Order>> GetAllAsync()
        {
            return Task.FromResult(_orders.ToList());
        }

        public Task<Order?> GetByIDAsync(int id)
        {
            Order? order = null;
            foreach (var a in _orders)
            {
                if (a.Id == id)
                {
                    order = a;
                    break;
                }

            }
            return Task.FromResult(order);
        }
        public Task<bool> DeleteAsync(int id) 
        {
            Order? found = null;
            foreach (Order o  in _orders)
            {
                if (o.Id == id)
                {
                    found = o;
                    break;
                }
            }
            if (found is null)
            {
                return Task.FromResult(false);
            }
            _orders.Remove(found);
            return Task.FromResult(true);
        }
        public Task<Order> AddAsync(Order order) 
        {
            int maxId = 0;
            foreach (Order o in _orders)
            {
                if (o.Id > maxId)
                {
                    maxId = o.Id;
                }
            }
            order.Id = maxId + 1;
            _orders.Add(order);
            return Task.FromResult(order);
        }
    }
}
