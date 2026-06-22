using FUNewsManagement.DataAccess.Models;
using FUNewsManagement.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FUNewsManagementRazorPages.Pages.News
{
    public class DetailModel : PageModel
    {
        private readonly INewsArticleService _newsService;

        public DetailModel(INewsArticleService newsService)
        {
            _newsService = newsService;
        }

        public NewsArticle Article { get; set; } = default!;

        public IActionResult OnGet(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return RedirectToPage("./Index");
            }

            // Gọi hàm lấy chi tiết bài viết kèm Include Category và Tags
            var article = _newsService.GetNewsArticleById(id);

            // Bảo mật: Nếu bài viết không tồn tại hoặc đã bị tắt trạng thái hiển thị (Inactive)
            if (article == null || article.NewsStatus != true)
            {
                return Page(); // Sẽ hiển thị khối thông báo Alert lỗi bên giao diện HTML
            }

            Article = article;
            return Page();
        }
    }
}