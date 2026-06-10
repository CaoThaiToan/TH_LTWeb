using BaiTapThucHanh.Data;
using BaiTapThucHanh.Models;
using BaiTapThucHanh.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace BaiTapThucHanh.Controllers
{
    public class CartController : Controller
    {
        private readonly AppDbContext _context;
        private const string CART_KEY = "ShoppingCartSession";

        public CartController(AppDbContext context)
        {
            _context = context;
        }

        // Xem giỏ hàng
        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CART_KEY) ?? new List<CartItem>();
            ViewBag.TotalSum = cart.Sum(item => item.Product.Price * item.Quantity);
            return View(cart);
        }

        // Thêm vào giỏ hàng
        public IActionResult AddToCart(int productId, int quantity = 1)
        {
            var product = _context.Products.Include(p => p.Category).FirstOrDefault(p => p.Id == productId);
            if (product == null)
            {
                return NotFound();
            }

            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CART_KEY) ?? new List<CartItem>();

            var existingItem = cart.FirstOrDefault(item => item.Product.Id == productId);
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                cart.Add(new CartItem { Product = product, Quantity = quantity });
            }

            HttpContext.Session.SetObjectAsJson(CART_KEY, cart);
            TempData["SuccessMessage"] = $"Đã thêm {quantity} '{product.Name}' vào giỏ hàng!";

            return RedirectToAction("Index");
        }

        // Cập nhật số lượng
        [HttpPost]
        public IActionResult UpdateQuantity(int productId, int quantity)
        {
            if (quantity < 1)
            {
                return RedirectToAction("RemoveFromCart", new { productId = productId });
            }

            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CART_KEY) ?? new List<CartItem>();
            var existingItem = cart.FirstOrDefault(item => item.Product.Id == productId);
            if (existingItem != null)
            {
                existingItem.Quantity = quantity;
            }

            HttpContext.Session.SetObjectAsJson(CART_KEY, cart);
            return RedirectToAction("Index");
        }

        // Xóa một sản phẩm khỏi giỏ
        public IActionResult RemoveFromCart(int productId)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CART_KEY) ?? new List<CartItem>();
            var itemToRemove = cart.FirstOrDefault(item => item.Product.Id == productId);
            if (itemToRemove != null)
            {
                cart.Remove(itemToRemove);
                TempData["SuccessMessage"] = $"Đã xóa '{itemToRemove.Product.Name}' khỏi giỏ hàng.";
            }

            HttpContext.Session.SetObjectAsJson(CART_KEY, cart);
            return RedirectToAction("Index");
        }

        // Xóa toàn bộ giỏ hàng
        public IActionResult ClearCart()
        {
            HttpContext.Session.Remove(CART_KEY);
            TempData["SuccessMessage"] = "Đã làm trống giỏ hàng.";
            return RedirectToAction("Index");
        }

        // Thanh toán giả lập
        public IActionResult Checkout()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CART_KEY) ?? new List<CartItem>();
            if (!cart.Any())
            {
                TempData["ErrorMessage"] = "Giỏ hàng của bạn đang trống!";
                return RedirectToAction("Index");
            }

            // Xóa giỏ hàng sau khi đặt hàng thành công
            HttpContext.Session.Remove(CART_KEY);
            TempData["CheckoutSuccess"] = true;
            return RedirectToAction("Index");
        }
    }
}
