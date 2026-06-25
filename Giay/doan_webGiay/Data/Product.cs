namespace khoaLuan_webGiay.Data;

public partial class Product
{
    // ID duy nhất của sản phẩm (Khóa chính)
    public int ProductId { get; set; }

    // Tên sản phẩm (Bắt buộc)
    public string ProductName { get; set; } = null!;

    // Giá bán của sản phẩm
    public decimal Price { get; set; }

    // Mô tả chi tiết sản phẩm (Có thể null)
    public string? Description { get; set; }

    // Phần trăm giảm giá (0 nếu không giảm)
    public int Discount { get; set; }

    // Số lượt xem (tăng lên mỗi khi có người click vào xem chi tiết)
    public int ViewCount { get; set; }

    // Điểm đánh giá trung bình (1 đến 5 sao)
    public decimal AverageRating { get; set; }

    // Tổng số lượng đã bán được
    public int TotalSold { get; set; }

    // Khóa ngoại liên kết tới bảng Category (Danh mục sản phẩm)
    public int? CategoryId { get; set; }

    // Ngày tạo sản phẩm để sắp xếp "Sản phẩm mới"
    public DateOnly? CreatedDate { get; set; }

    // Tên file hình ảnh đại diện của sản phẩm
    public string? ImageUrl { get; set; }

    // --- Các Navigation Properties (Dùng để Entity Framework tự động JOIN các bảng) ---

    // Một sản phẩm có thể nằm trong nhiều Giỏ hàng
    public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

    // Liên kết 1-N: Sản phẩm này thuộc về Danh mục nào
    public virtual Category? Category { get; set; }

    // Một sản phẩm có thể nằm trong nhiều Đơn hàng khác nhau
    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    // Liên kết 1-N: Bảng ProductSize (Quản lý số lượng tồn kho theo từng Size giày)
    public virtual ICollection<ProductSize> ProductSizes { get; set; } = new List<ProductSize>();

    // Danh sách các Đánh giá/Bình luận của sản phẩm này
    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    // Sản phẩm này đang nằm trong bao nhiêu Danh sách yêu thích
    public virtual ICollection<WishList> WishLists { get; set; } = new List<WishList>();
}
