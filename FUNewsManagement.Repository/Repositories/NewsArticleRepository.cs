using FUNewsManagement.DataAccess.DAO;
using FUNewsManagement.DataAccess.Models;
using FUNewsManagement.Repository.Interfaces;

namespace FUNewsManagement.Repository.Repositories;

public class NewsArticleRepository : INewsArticleRepository
{
    public List<NewsArticle> GetNewsArticles(string keyword)
    {
        return NewsArticleDAO.Instance.GetNewsArticles(keyword);
    }

    public void AddNews(NewsArticle article, int[] selectedTags)
    {
        NewsArticleDAO.Instance.AddNews(article, selectedTags);
    }

    public void UpdateNews(NewsArticle article)
    {
        NewsArticleDAO.Instance.UpdateNews(article);
    }

    public void DeleteNews(string id)
    {
        NewsArticleDAO.Instance.DeleteNews(id);
    }

    public string GetNextNewsArticleId()
    {
        // Gọi thông qua Singleton Instance của DAO
        return NewsArticleDAO.Instance.GetNextNewsArticleId();
    }


    public void UpdateNewsWithTags(NewsArticle article, int[] selectedTags)
    {
        // Gọi thông qua Singleton Instance của DAO
        NewsArticleDAO.Instance.UpdateNewsWithTags(article, selectedTags);
    }
    public List<NewsArticle> GetNewsHistoryByAccountId(short accountId)
    {
        return NewsArticleDAO.Instance.GetNewsHistoryByAccountId(accountId);
    }

    public NewsArticle GetNewsArticleDetails(string id)
    {
        return NewsArticleDAO.Instance.GetNewsArticleDetails(id);
    }
    public List<NewsArticle> GetActiveNewsArticles()
    {
        return NewsArticleDAO.Instance.GetActiveNewsArticles();
    }

    public List<NewsArticle> GetReportStatistics(DateTime startDate, DateTime endDate)
    {
        return NewsArticleDAO.Instance.GetReportStatistics(startDate, endDate);
    }

    public NewsArticle GetNewsArticleById(string id)
    {
        return NewsArticleDAO.Instance.GetNewsArticleById(id);
    }
    
}