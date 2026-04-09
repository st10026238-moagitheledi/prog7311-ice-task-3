using Microsoft.AspNetCore.Mvc;
using EcommerceConsoleApp.Models;
using EcommerceConsoleApp.Services;

namespace EcommerceConsoleApp.Controllers
{
    public class ShopController : Controller
    {
        private readonly ProductRepository _repo;
        private readonly OrderService _orderService;

        // Temporary in-memory cart
        private static Cart _cart = new Cart();

        public ShopController()
        {
            _repo = new ProductRepository();
            _orderService = new OrderService();
        }

        // 1. List Products
        public IActionResult Index()
        {
            var products = _repo.GetAll();
            return View(products);
        }

        // 2. Add to Cart
        public IActionResult AddToCart(int id)
        {
            var product = _repo.GetById(id);

            if (product != null)
            {
                var item = _cart.Items.FirstOrDefault(i => i.Product.Id == id);

                if (item != null)
                    item.Quantity++;
                else
                    _cart.Items.Add(new CartItem { Product = product, Quantity = 1 });
            }

            return RedirectToAction("Index");
        }

        // 3. View Cart
        public IActionResult Cart()
        {
            return View(_cart);
        }

        // 4. Checkout
        public IActionResult Checkout()
        {
            if (!_cart.Items.Any())
            {
                return RedirectToAction("Cart");
            }

            var order = new Order
            {
                Items = new List<CartItem>(_cart.Items)
            };

            _orderService.PlaceOrder(order);

            _cart.Items.Clear();

            return View(order);
        }
    }
}
