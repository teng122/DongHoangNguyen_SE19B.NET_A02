using FUNewsManagement.DataAccess.Models;

namespace FUNewsManagement.Service.Interfaces
{
    public interface INewsArticleService
    {
        List<NewsArticle> GetNewsArticles(string keyword);
        void AddNews(NewsArticle article, int[] selectedTags);
        void UpdateNews(NewsArticle article);
        void DeleteNews(string id);
        string GetNextNewsArticleId();
        void UpdateNewsWithTags(NewsArticle article, int[] selectedTags);
        List<NewsArticle> GetNewsHistoryByAccountId(short accountId);
        NewsArticle GetNewsArticleDetails(string id);
        List<NewsArticle> GetActiveNewsArticles();
        List<NewsArticle> GetReportStatistics(DateTime startDate, DateTime endDate);
        NewsArticle GetNewsArticleById(string id);
    }

}
