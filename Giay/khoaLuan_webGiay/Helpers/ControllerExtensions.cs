using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace khoaLuan_webGiay.Helpers
{
    /// <summary>
    /// Lớp ControllerExtensions chứa các phương thức mở rộng (Extension Methods) hỗ trợ cho Controller.
    /// </summary>
    public static class ControllerExtensions
    {
        /// <summary>
        /// Phương thức RenderViewAsync dùng để chuyển đổi (render) một View thành chuỗi (string) HTML.
        /// Tính năng này thường được dùng khi làm Ajax: Controller sẽ render HTML của Partial View và gửi về cho JavaScript cập nhật giao diện mà không phải load lại toàn bộ trang.
        /// </summary>
        /// <param name="controller">Controller hiện tại đang xử lý request.</param>
        /// <param name="viewName">Tên của file View cần render (ví dụ: "_CartItem").</param>
        /// <param name="model">Dữ liệu Model truyền vào cho View đó để hiển thị.</param>
        /// <param name="partial">Đánh dấu true nếu đây là Partial View (View thành phần), false nếu là View đầy đủ.</param>
        /// <returns>Chuỗi (string) chứa đoạn mã HTML sau khi đã được render.</returns>
        public static async Task<string> RenderViewAsync<TModel>(this Controller controller, string viewName, TModel model, bool partial = false)
        {
            // 1. Gán model dữ liệu vào ViewData để View có thể đọc được dữ liệu này
            controller.ViewData.Model = model;

            // 2. Tạo một StringWriter để hứng kết quả HTML sắp được tạo ra thay vì trả trực tiếp về trình duyệt
            using var writer = new StringWriter();
            
            // 3. Gọi dịch vụ ViewEngine của hệ thống ASP.NET Core để thực hiện tìm kiếm file View
            var viewEngine = controller.HttpContext.RequestServices.GetService(typeof(ICompositeViewEngine)) as ICompositeViewEngine;

            // 4. Tìm kiếm file View dựa theo ngữ cảnh hiện tại và tên file viewName
            var viewResult = viewEngine.FindView(controller.ControllerContext, viewName, !partial);
            
            // 5. Kiểm tra nếu file View không tồn tại thì ném ra lỗi để dễ dàng debug
            if (!viewResult.Success)
            {
                throw new InvalidOperationException($"Không tìm thấy view: {viewName}");
            }

            // 6. Khởi tạo một ngữ cảnh ViewContext, cung cấp đầy đủ các thành phần cần thiết để render như ViewData, TempData, Writer...
            var viewContext = new ViewContext(
                controller.ControllerContext,
                viewResult.View,
                controller.ViewData,
                controller.TempData,
                writer,
                new HtmlHelperOptions()
            );

            // 7. Thực thi quá trình render View thành HTML và ghi vào writer (được chạy bất đồng bộ)
            await viewResult.View.RenderAsync(viewContext);
            
            // 8. Trả về toàn bộ nội dung HTML dưới dạng chuỗi
            return writer.GetStringBuilder().ToString();
        }
    }
}
