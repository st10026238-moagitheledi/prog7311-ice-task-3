using EcommerceConsoleApp.Models;

namespace EcommerceConsoleApp.Services
{
    public class OrderService
    {
        private readonly List<Order> _orders = new();

        public void PlaceOrder(Order order)
        {
            _orders.Add(order);
        }

        public IEnumerable<Order> GetAllOrders() => _orders;
    }
}
