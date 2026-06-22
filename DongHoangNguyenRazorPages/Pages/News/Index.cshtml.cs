using FUNewsManagement.DataAccess.Models;
using FUNewsManagement.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FUNewsManagementRazorPages.Pages.News
{
    public class IndexModel : PageModel
    {
        private readonly INewsArticleService _newsService;

        public IndexModel(INewsArticleService newsService)
        {
            _newsService = newsService;
        }

        public IList<NewsArticle> NewsArticles { get; set; } = default!;
        public string CurrentSearch { get; set; } = string.Empty;

        public void OnGet(string searchString)
        {
            CurrentSearch = searchString ?? string.Empty;

            // 1. Lấy toàn bộ danh sách tin tức từ Service lên
            var allArticles = _newsService.GetNewsArticles(CurrentSearch) ?? new List<NewsArticle>();

            // 2. Nghiệp vụ: Chỉ hiển thị bài viết Active (NewsStatus == true) cho Guest và Lecturer xem công khai
            NewsArticles = allArticles.Where(a => a.NewsStatus == true).ToList();
        }
    }
}