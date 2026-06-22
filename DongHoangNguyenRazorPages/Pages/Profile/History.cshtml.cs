using FUNewsManagement.DataAccess.Models;
using FUNewsManagement.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DongHoangNguyenRazorPages.Pages.Profile
{
    public class HistoryModel : PageModel
    {
        private readonly INewsArticleService _newsService;

        public HistoryModel(INewsArticleService newsService)
        {
            _newsService = newsService;
        }

        // Danh sách chứa các bài viết do tài khoản này tạo ra
        public IList<FUNewsManagement.DataAccess.Models.NewsArticle> MyArticles { get; set; } = default!;

        public IActionResult OnGet()
        {
            // 1. Kiểm tra trạng thái đăng nhập từ Session
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToPage("/Login");
            }

            // 2. Bảo mật: Đảm bảo chỉ có Staff (Role == 1) hoặc Lecturer (Role == 2) được xem lịch sử nếu đề bài yêu cầu
            var role = HttpContext.Session.GetInt32("Role");
            if (role != 1 && role != 2)
            {
                return RedirectToPage("/Login");
            }

            // 3. Gọi Service lấy danh sách bài viết theo ID tài khoản hiện tại
            // (Hãy đảm bảo hàm ở tầng Service của bạn nhận short và chuyển tiếp trọn vẹn xuống hàm DAO)
            MyArticles = _newsService.GetNewsHistoryByAccountId((short)userId.Value) ?? new List<FUNewsManagement.DataAccess.Models.NewsArticle>();

            return Page();
        }
    }
}