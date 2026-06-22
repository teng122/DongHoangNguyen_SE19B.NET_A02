using FUNewsManagement.DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace FUNewsManagement.DataAccess.DAO
{
    public class NewsArticleDAO
    {
        private readonly FUNewsManagementContext _context;
        private static NewsArticleDAO instance = null;
        private static readonly object instanceLock = new object();

        public NewsArticleDAO()
        {
            _context = new FUNewsManagementContext(); // Hoặc inject qua DI tùy cấu hình của bạn
        }

        public static NewsArticleDAO Instance
        {
            get
            {
                lock (instanceLock)
                {
                    if (instance == null) instance = new NewsArticleDAO();
                    return instance;
                }
            }
        }

        // Hàm lấy danh sách kèm tìm kiếm theo Title hoặc Headline
        public List<NewsArticle> GetNewsArticles(string keyword)
        {
            var query = _context.NewsArticles
                                .Include(n => n.Category)
                                .Include(n => n.CreatedBy)
                                .Include(n => n.Tags)
                                .AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                keyword = keyword.ToLower();
                query = query.Where(n => n.NewsTitle.ToLower().Contains(keyword)
                                      || n.Headline.ToLower().Contains(keyword));
            }

            return query.OrderByDescending(n => n.CreatedDate).ToList(); // Sắp xếp theo ngày tạo mới nhất
        }

        public void AddNews(NewsArticle article, int[] selectedTags)
        {
            try
            {
                // 1. Reset sạch sẽ bộ nhớ đệm Tracker
                _context.ChangeTracker.Clear();

                article.NewsArticleId = GetNextNewsArticleId();

                // 2. Khởi tạo danh sách Tags mới cho bài viết
                article.Tags = new List<Tag>();

                // 3. Đính kèm các Tag ảo dựa trên mảng ID được truyền xuống từ giao diện
                if (selectedTags != null && selectedTags.Any())
                {
                    foreach (var tagId in selectedTags)
                    {
                        // Tạo thực thể ảo (Stub) chỉ mang ID
                        var stubTag = new Tag { TagId = tagId };

                        // Đính kèm vào context dưới dạng Unchanged để tránh bị INSERT mới
                        _context.Tags.Attach(stubTag);
                        _context.Entry(stubTag).State = EntityState.Unchanged;

                        // Nối thẻ ảo này vào danh sách của bài viết
                        article.Tags.Add(stubTag);
                    }
                }

                // 4. Thêm bài viết mới (EF Core sẽ tự động bắt cặp và lưu vào bảng trung gian)
                _context.NewsArticles.Add(article);
                _context.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                // 5. Dọn dẹp tracker để tránh ảnh hưởng các request sau
                _context.ChangeTracker.Clear();
            }
        }

        public void DeleteNews(string id)
        {
            try
            {
                // 1. Reset sạch tracker để tránh các thực thể cũ làm nghẽn quá trình xóa
                _context.ChangeTracker.Clear();

                // 2. Tìm bài viết kèm theo danh sách Tags của nó
                var article = _context.NewsArticles
                                      .Include(a => a.Tags)
                                      .FirstOrDefault(a => a.NewsArticleId == id);

                if (article != null)
                {
                    // 3. Xóa sạch các mối liên kết Nhiều-Nhiều liên quan đến bài viết này trước
                    // Lệnh này sẽ clear dữ liệu ở bảng trung gian ngầm
                    article.Tags.Clear();
                    _context.SaveChanges();

                    // 4. Tiến hành xóa bỏ hoàn toàn bài viết
                    _context.NewsArticles.Remove(article);
                    _context.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                // 5. Làm sạch tracker một lần nữa sau khi hoàn tất
                _context.ChangeTracker.Clear();
            }
        }

        public string GetNextNewsArticleId()
        {
            // Lấy toàn bộ danh sách để tìm Id lớn nhất
            var allArticles = _context.NewsArticles.ToList();

            if (!allArticles.Any()) return "1";

            // Chuyển Id từ string sang int để tìm Max, sau đó cộng 1 và đổi lại thành string
            int maxId = allArticles.Max(a => int.TryParse(a.NewsArticleId, out int id) ? id : 0);
            return (maxId + 1).ToString();
        }

        public void UpdateNews(NewsArticle article)
        {
            try
            {
                _context.ChangeTracker.Clear();

                var existing = _context.NewsArticles.FirstOrDefault(a => a.NewsArticleId == article.NewsArticleId);
                if (existing != null)
                {
                    // Giữ nguyên thông tin gốc của người tạo
                    // article.CreatedById = existing.CreatedById;
                    // article.CreatedDate = existing.CreatedDate;

                    // Cập nhật thông tin nội dung từ Form
                    existing.NewsTitle = article.NewsTitle;
                    existing.Headline = article.Headline;
                    existing.NewsSource = article.NewsSource;
                    existing.CategoryId = article.CategoryId;
                    existing.NewsContent = article.NewsContent;
                    existing.NewsStatus = article.NewsStatus;

                    // GÁN THÔNG TIN NGƯỜI SỬA VÀ NGÀY CHỈNH SỬA
                    existing.UpdatedById = article.UpdatedById;
                    existing.ModifiedDate = article.ModifiedDate;

                    _context.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                _context.ChangeTracker.Clear();
            }
        }

        // 2. SỬA HÀM UPDATE CÓ KÈM CẬP NHẬT TAGS (UpdateNewsWithTags)
        public void UpdateNewsWithTags(NewsArticle article, int[] selectedTags)
        {
            // 1. Tải bài viết cũ từ DB lên kèm theo danh sách Tags hiện tại của nó
            var existingArticle = _context.NewsArticles
                .Include(a => a.Tags)
                .FirstOrDefault(a => a.NewsArticleId == article.NewsArticleId);

            if (existingArticle != null)
            {
                // 2. Cập nhật các thông tin cơ bản của bài viết
                existingArticle.NewsTitle = article.NewsTitle;
                existingArticle.Headline = article.Headline;
                existingArticle.NewsContent = article.NewsContent;
                existingArticle.NewsSource = article.NewsSource;
                existingArticle.CategoryId = article.CategoryId;
                existingArticle.UpdatedById = article.UpdatedById;
                existingArticle.ModifiedDate = article.ModifiedDate;
                existingArticle.NewsStatus = article.NewsStatus;

                // 3. Xóa sạch các mối quan hệ Tags cũ đang có trong bảng trung gian
                existingArticle.Tags.Clear();

                // 4. Nạp các Tag mới dựa vào mảng selectedTags
                if (selectedTags != null && selectedTags.Any())
                {
                    foreach (var tagId in selectedTags)
                    {
                        // Thay vì tự tạo 'new Tag' rồi Attach gây lỗi trùng key, 
                        // ta tìm trực tiếp Tag đang được context quản lý (hoặc lấy từ DB nếu chưa có trong tracker)
                        var tagEntity = _context.Tags.Find(tagId);

                        if (tagEntity != null)
                        {
                            // Thêm trực tiếp thực thể này vào bài viết tin tức
                            existingArticle.Tags.Add(tagEntity);
                        }
                    }
                }

                // 5. Lưu lại thay đổi (EF Core sẽ tự tính toán để chỉ xóa/thêm bản ghi trong bảng trung gian)
                _context.SaveChanges();
            }
        }

        // Lấy danh sách bài viết được tạo bởi một AccountId cụ thể
        public List<NewsArticle> GetNewsHistoryByAccountId(short accountId)
        {
            return _context.NewsArticles
                .Include(a => a.Category) // Nạp kèm danh mục để hiển thị tên danh mục
                .Include(a => a.Tags)     // Nạp kèm các thẻ tag liên quan
                .Where(a => a.CreatedById == accountId)
                .OrderByDescending(a => a.CreatedDate) // Bài viết mới nhất xếp lên đầu
                .AsNoTracking()
                .ToList();
        }

        // Lấy danh sách tin tức đang Active (Dành cho Lecturer xem)
        public List<NewsArticle> GetActiveNewsArticles()
        {
            return _context.NewsArticles
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .Include(n => n.Tags)
                .Where(n => n.NewsStatus == true) // Lọc bắt buộc theo yêu cầu đề bài
                .OrderByDescending(n => n.CreatedDate)
                .AsNoTracking()
                .ToList();
        }

        // Lấy chi tiết 1 bài viết đầy đủ thông tin phục vụ View phụ
        public NewsArticle GetNewsArticleDetails(string id)
        {
            return _context.NewsArticles
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .Include(n => n.Tags)
                .FirstOrDefault(n => n.NewsArticleId == id);
        }

        // Hàm lấy danh sách bài viết phục vụ báo cáo thống kê
        public List<NewsArticle> GetReportStatistics(DateTime startDate, DateTime endDate)
        {
            // Đảm bảo lấy từ 00:00:00 của ngày bắt đầu đến 23:59:59 của ngày kết thúc
            var start = startDate.Date;
            var end = endDate.Date.AddDays(1).AddTicks(-1);

            return _context.NewsArticles
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .Where(n => n.CreatedDate >= start && n.CreatedDate <= end)
                .OrderByDescending(n => n.CreatedDate) // Sắp xếp giảm dần theo ngày tạo
                .AsNoTracking()
                .ToList();
        }

        public NewsArticle GetNewsArticleById(string id)
        {
            using (var context = new FUNewsManagementContext())
            {
                return context.NewsArticles
                    .Include(n => n.Category)
                    .Include(n => n.Tags) // Nạp kèm danh sách Tags của bài viết
                    .FirstOrDefault(n => n.NewsArticleId == id);
            }
        }
    }
}
