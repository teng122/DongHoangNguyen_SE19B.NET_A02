using FUNewsManagement.DataAccess.DAO;
using FUNewsManagement.DataAccess.Models;
using FUNewsManagement.Repository.Interfaces;
using FUNewsManagement.Repository.Repositories;
using FUNewsManagement.Service.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace FUNewsManagement.Service.Services;

public class NewsArticleService : INewsArticleService
{
    private readonly INewsArticleRepository _newsRepository;

    // Constructor Injection
    public NewsArticleService(INewsArticleRepository newsRepository)
    {
        _newsRepository = newsRepository;
    }

    public List<NewsArticle> GetNewsArticles(string keyword)
    {
        return _newsRepository.GetNewsArticles(keyword);
    }

    public void AddNews(NewsArticle article, int[] selectedTags)
    {
        _newsRepository.AddNews(article, selectedTags);
    }

    public void UpdateNews(NewsArticle article)
    {
        _newsRepository.UpdateNews(article);
    }

    public void DeleteNews(string id)
    {
        _newsRepository.DeleteNews(id);
    }
    public string GetNextNewsArticleId()
    {
        // Gọi xuống tầng Repository
        return _newsRepository.GetNextNewsArticleId();
    }

    public void UpdateNewsWithTags(NewsArticle article, int[] selectedTags)
    {
        _newsRepository.UpdateNewsWithTags(article, selectedTags);
    }

    public List<NewsArticle> GetNewsHistoryByAccountId(short accountId)
    {
        return _newsRepository.GetNewsHistoryByAccountId(accountId);
    }

    public NewsArticle GetNewsArticleDetails(string id)
    {
        return _newsRepository.GetNewsArticleDetails(id);
    }

    public List<NewsArticle> GetActiveNewsArticles()
    {
        return _newsRepository.GetActiveNewsArticles();
    }

    public List<NewsArticle> GetReportStatistics(DateTime startDate, DateTime endDate)
    {
        return _newsRepository.GetReportStatistics(startDate, endDate);
    }

    public NewsArticle GetNewsArticleById(string id)
    {
        return _newsRepository.GetNewsArticleById(id);
    }
}
