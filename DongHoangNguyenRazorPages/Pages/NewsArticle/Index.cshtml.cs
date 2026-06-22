using DongHoangNguyenRazorPages.Hubs;
using FUNewsManagement.DataAccess.Models;
using FUNewsManagement.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.SignalR;

namespace DongHoangNguyenRazorPages.Pages.NewsArticle
{
    public class IndexModel : PageModel
    {
        private readonly INewsArticleService _newsService;
        private readonly ICategoryService _categoryService;
        private readonly ITagService _tagService;
        private readonly IHubContext<NewsHub> _hubContext;

        // Bạn kiểm tra lại Constructor nếu dự án chưa có ITagService thì bổ sung vào, hoặc dùng hàm lấy Tags từ _newsService
        public IndexModel(
            INewsArticleService newsService,
            ICategoryService categoryService,
            ITagService tagService,
            IHubContext<NewsHub> hubContext)
        {
            _newsService = newsService;
            _categoryService = categoryService;
            _tagService = tagService;
            _hubContext = hubContext;
        }

        public IList<FUNewsManagement.DataAccess.Models.NewsArticle> NewsArticles { get; set; } = default!;
        public List<FUNewsManagement.DataAccess.Models.Category> Categories { get; set; } = default!;

        // Khai báo danh sách chứa tất cả các Tags có trong hệ thống để đưa lên dropdown Select2
        public List<FUNewsManagement.DataAccess.Models.Tag> AllTags { get; set; } = new();

        [BindProperty]
        public FUNewsManagement.DataAccess.Models.NewsArticle ArticleForm { get; set; } = new();

        // THAY THẾ TagString: Chuyển sang hứng danh sách các TagId được tick chọn từ giao diện Select2
        [BindProperty]
        public List<int> SelectedTagIds { get; set; } = new();

        public void OnGet()
        {
            // Bảo mật: Chỉ cho phép Staff (Role == 1) quản lý
            var role = HttpContext.Session.GetInt32("Role");
            if (role != 1) { Response.Redirect("/Login"); return; }

            NewsArticles = _newsService.GetNewsArticles("");
            Categories = _categoryService.GetAll().Where(c => c.IsActive == true).ToList();

            // Lấy toàn bộ danh sách Tag từ Database lên để nạp vào Select2
            // (Nếu tầng Service của bạn dùng tên hàm khác như GetAll() hoặc GetTags(), hãy đổi lại cho đúng nhé)
            AllTags = _tagService.GetAllTags() ?? new List<Tag>();
        }

        // 1. Thêm bài viết mới và phát tín hiệu Real-time
        public async Task<IActionResult> OnPostCreateAsync()
        {
            var userId = HttpContext.Session.GetInt32("UserId") ?? 1;
            ArticleForm.CreatedById = (short)userId;
            ArticleForm.CreatedDate = DateTime.Now;
            ArticleForm.NewsStatus = true;

            // Sử dụng mảng ID (SelectedTagIds) thay vì cắt chuỗi thủ công
            // Truyền SelectedTagIds.ToArray() hoặc tùy theo hàm Service xử lý mảng int/List của bạn
            _newsService.AddNews(ArticleForm, SelectedTagIds.ToArray());

            // PHÁT TÍN HIỆU REAL-TIME
            await _hubContext.Clients.All.SendAsync("LoadNewsData");

            return RedirectToPage("./Index");
        }

        // 2. Sửa bài viết và phát tín hiệu Real-time
        public async Task<IActionResult> OnPostEditAsync()
        {
            var userId = HttpContext.Session.GetInt32("UserId") ?? 1;
            var existing = _newsService.GetNewsArticleById(ArticleForm.NewsArticleId);
            if (existing != null)
            {
                existing.NewsTitle = ArticleForm.NewsTitle;
                existing.Headline = ArticleForm.Headline;
                existing.NewsContent = ArticleForm.NewsContent;
                existing.NewsSource = ArticleForm.NewsSource;
                existing.CategoryId = ArticleForm.CategoryId;
                existing.UpdatedById = (short)userId;
                existing.ModifiedDate = DateTime.Now;

                // Cập nhật bài viết dựa trên danh sách các Tag ID mới được chọn
                _newsService.UpdateNewsWithTags(existing, SelectedTagIds.ToArray());

                // PHÁT TÍN HIỆU REAL-TIME
                await _hubContext.Clients.All.SendAsync("LoadNewsData");
            }
            return RedirectToPage("./Index");
        }

        // 3. Xóa bài viết và phát tín hiệu Real-time
        public async Task<IActionResult> OnPostDeleteAsync(string id)
        {
            _newsService.DeleteNews(id);

            // PHÁT TÍN HIỆU REAL-TIME
            await _hubContext.Clients.All.SendAsync("LoadNewsData");

            return RedirectToPage("./Index");
        }

        // Thêm hàm này vào trong Class IndexModel của Index.cshtml.cs
        public async Task<IActionResult> OnPostToggleStatusAsync(string id, bool status)
        {
            var existing = _newsService.GetNewsArticleById(id);
            if (existing != null)
            {
                existing.NewsStatus = status;
                existing.ModifiedDate = DateTime.Now;

                // Cập nhật lại vào DB (truyền kèm mảng trống hoặc giữ nguyên tag tùy cấu trúc hàm của bạn)
                _newsService.UpdateNewsWithTags(existing, existing.Tags?.Select(t => t.TagId).ToArray() ?? Array.Empty<int>());

                // Phát tín hiệu SignalR cập nhật Real-time sang cho các máy khác đang xem bảng tin tức
                await _hubContext.Clients.All.SendAsync("LoadNewsData");
            }
            return new JsonResult(new { success = true });
        }
    }
}