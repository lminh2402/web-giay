namespace khoaLuan_webGiay.Data;

public partial class User
{
    // Khóa chính: ID Người dùng
    public int UserId { get; set; }

    // Tên đăng nhập
    public string UserName { get; set; } = null!;

    // Mật khẩu (Hiện tại đang lưu text thường, thực tế nên mã hóa MD5/BCrypt)
    public string Password { get; set; } = null!;

    // Địa chỉ Email (Dùng để đăng nhập hoặc lấy lại mật khẩu)
    public string Email { get; set; } = null!;

    // Họ và tên thật
    public string? FullName { get; set; }

    // Vai trò của người dùng (Thường là "Admin" hoặc "User")
    public string? Role { get; set; }

    // Ngày tạo tài khoản
    public DateOnly? CreatedDate { get; set; }

    // Số điện thoại cá nhân
    public string? PhoneNumber { get; set; }

    // Địa chỉ giao hàng mặc định
    public string? Address { get; set; }

    // Tên file ảnh đại diện (Avatar)
    public string? ImageUrl { get; set; }

    // Giới tính (True = Nam, False = Nữ)
    public bool? Gender { get; set; }

    // Ngày tháng năm sinh
    public DateOnly? DateOfBirth { get; set; }

    // --- Các Navigation Properties (Mối quan hệ với các bảng khác) ---

    // Một User có thể có nhiều Giỏ hàng (Nhưng thường chỉ 1 giỏ Active)
    public virtual ICollection<Cart> Carts { get; set; } = new List<Cart>();

    // Lịch sử chat của User với Admin (Chatbot)
    public virtual ICollection<ChatHistory> ChatHistories { get; set; } = new List<ChatHistory>();

    // Lịch sử xác nhận mã OTP qua Email
    public virtual ICollection<EmailConfirmation> EmailConfirmations { get; set; } = new List<EmailConfirmation>();

    // Danh sách các Đơn hàng mà User này đã đặt
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    // Danh sách các đánh giá (Review) sản phẩm của User này
    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    // Danh sách các sản phẩm Yêu thích (WishList)
    public virtual ICollection<WishList> WishLists { get; set; } = new List<WishList>();
}
