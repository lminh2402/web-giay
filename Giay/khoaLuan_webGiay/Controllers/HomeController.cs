using khoaLuan_webGiay.Data;
using khoaLuan_webGiay.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace khoaLuan_webGiay.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly KhoaLuanContext _context;

        public HomeController(KhoaLuanContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // Giao diện chính của Trang chủ (Hiển thị sản phẩm)
        public async Task<IActionResult> Index(int? Category, int page = 1, int pageSize = 9)
        {
            // 1. Lấy toàn bộ sản phẩm dưới dạng Query (Chưa chạy xuống Database ngay)
            var productQuery = _context.Products.AsQueryable();

            // 2. Nếu người dùng chọn lọc theo Danh mục, thêm điều kiện Where
            if (Category.HasValue)
            {
                productQuery = productQuery.Where(p => p.CategoryId == Category.Value);
            }

            // 3. Đếm tổng số sản phẩm để làm chức năng Phân trang
            int totalItems = await productQuery.CountAsync();

            // 4. Lấy danh sách sản phẩm cho trang hiện tại (Sắp xếp mới nhất -> Cắt bỏ các trang trước -> Lấy số lượng của 1 trang)
            var products = await productQuery
                .OrderByDescending(p => p.CreatedDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(ProjectToProductVM()) // Biến đổi từ Entity sang ViewModel để tránh lộ dữ liệu thừa
                .ToListAsync();

            // 5. Lấy danh sách Sản phẩm Nổi bật (Dựa trên số lượng bán, lượt xem và điểm đánh giá)
            var featuredProducts = await _context.Products
                .Where(p =>
                    (p.TotalSold >= 1 && p.AverageRating >= 4.0m) ||
                    (p.ViewCount >= 5 && p.AverageRating >= 3.5m) ||
                    (p.ViewCount >= 10 && p.TotalSold == 0 && p.AverageRating == 0))
                .OrderByDescending(p => p.AverageRating)
                .ThenByDescending(p => p.TotalSold)
                .ThenByDescending(p => p.ViewCount)
                .Take(8) // Lấy top 8 sản phẩm
                .Select(ProjectToProductVM())
                .ToListAsync();

            // 6. Lấy top 8 Sản phẩm Mới nhất
            var newProducts = await _context.Products
                .OrderByDescending(p => p.CreatedDate)
                .Take(8)
                .Select(ProjectToProductVM())
                .ToListAsync();

            // 7. Lấy top 8 Sản phẩm Bán chạy nhất
            var bestSellingProducts = await _context.Products
                .OrderByDescending(p => p.TotalSold)
                .Take(8)
                .Select(ProjectToProductVM())
                .ToListAsync();

            // 8. Đóng gói dữ liệu phân trang
            var paginatedResult = new PaginatedList<ProductVM>(products, totalItems, page, pageSize);

            // 9. Đóng gói toàn bộ các danh sách sản phẩm vào chung 1 HomeVM để gửi ra View
            var homeVM = new HomeVM
            {
                PaginatedProducts = paginatedResult,
                FeaturedProducts = featuredProducts,
                NewProducts = newProducts,
                BestSellingProducts = bestSellingProducts
            };

            // Lưu lại ID danh mục đang chọn để View in đậm menu
            ViewBag.CurrentCategory = Category;

            return View(homeVM);
        }

        private static Expression<Func<Product, ProductVM>> ProjectToProductVM()
        {
            return p => new ProductVM
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                Price = p.Price,
                Discount = p.Discount,
                ImageUrl = p.ImageUrl,
                Rating = (int?)Math.Round(p.AverageRating),
                TotalSold = p.TotalSold,
                ViewCount = p.ViewCount
            };
        }

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.ProductId == id);
        }
    }
}