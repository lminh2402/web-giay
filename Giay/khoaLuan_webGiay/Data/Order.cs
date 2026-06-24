namespace khoaLuan_webGiay.Data;

public partial class Order
{
    // Khóa chính: ID Đơn hàng
    public int OrderId { get; set; }

    // Khóa ngoại: ID Người đặt hàng
    public int? UserId { get; set; }

    // Ngày giờ đặt hàng
    public DateTime? OrderDate { get; set; }

    // Tổng tiền thanh toán của đơn hàng (Sau khi trừ giảm giá + Phí ship)
    public decimal TotalAmount { get; set; }

    // Trạng thái đơn hàng (Pending, Shipped, Completed, Cancelled...)
    public string? OrderStatus { get; set; }

    // Địa chỉ giao hàng cụ thể
    public string? ShippingAddress { get; set; }

    // Email liên hệ của đơn hàng
    public string? Email { get; set; }

    // Số điện thoại người nhận
    public string? PhoneNumber { get; set; }

    // Tên người nhận hàng
    public string? FullName { get; set; }

    // Xác nhận đã xử lý chưa
    public bool IsConfirmed { get; set; }

    // --- Các Navigation Properties ---
    
    // Liên kết với bảng xác nhận qua Email
    public virtual ICollection<MailConfirmation> MailConfirmations { get; set; } = new List<MailConfirmation>();

    // Liên kết 1-N với OrderItem (Một đơn hàng có nhiều món hàng bên trong)
    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    // Liên kết tới User đặt đơn hàng này
    public virtual User? User { get; set; }
}
