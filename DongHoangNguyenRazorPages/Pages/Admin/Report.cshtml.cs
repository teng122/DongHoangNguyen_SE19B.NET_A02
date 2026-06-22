using FUNewsManagement.DataAccess.Models;
using FUNewsManagement.Service.Interfaces; // Hãy đổi lại theo đúng namespace Service bài của bạn
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DongHoangNguyenRazorPages.Pages.Admin
{
    public class ReportModel : PageModel
    {
        private readonly INewsArticleService _newsService; // Hoặc Service tương đương để lấy bài viết

        public ReportModel(INewsArticleService newsService)
        {
            _newsService = newsService;
        }

        [BindProperty(SupportsGet = true)]
        public DateTime? StartDate { get; set; }

        [BindProperty(SupportsGet = true)]
        public DateTime? EndDate { get; set; }

        public IList<FUNewsManagement.DataAccess.Models.NewsArticle> ReportData { get; set; } = default!;

        public IActionResult OnGet()
        {
            // 1. Phân quyền bảo mật: Chỉ cho phép Admin truy cập trang báo cáo
            var role = HttpContext.Session.GetString("Role");
            if (role != "Admin")
            {
                return RedirectToPage("/Login");
            }

            // 2. Nếu người dùng đã chọn đầy đủ cả StartDate và EndDate
            if (StartDate.HasValue && EndDate.HasValue)
            {
                // Chuẩn hóa thời gian: StartDate bắt đầu từ 00:00:00 và EndDate kết thúc vào lúc 23:59:59 cùng ngày
                DateTime start = StartDate.Value.Date;
                DateTime end = EndDate.Value.Date.AddDays(1).AddTicks(-1);

                // Lấy toàn bộ danh sách bài viết từ tầng Service lên (truyền rỗng để lấy hết bài viết)
                var allArticles = _newsService.GetNewsArticles("") ?? new List<FUNewsManagement.DataAccess.Models.NewsArticle>();

                // Thực hiện ép điều kiện lọc theo khoảng thời gian và Sắp xếp giảm dần (Descending) theo CreatedDate
                ReportData = allArticles
                    .Where(a => a.CreatedDate >= start && a.CreatedDate <= end)
                    .OrderByDescending(a => a.CreatedDate)
                    .ToList();
            }

            return Page();
        }
    }
}