using FUNewsManagement.DataAccess.Models;

namespace FUNewsManagement.DataAccess.DAO;

public class CategoryDAO
{
    private readonly FUNewsManagementContext _context;

    public CategoryDAO(FUNewsManagementContext context)
    {
        _context = context;
    }

    public List<Category> GetAll()
    {
        return _context.Categories.ToList();
    }

    public Category? GetById(short id)
    {
        return _context.Categories.Find(id);
    }

    public void Add(Category category)
    {
        _context.Categories.Add(category);
        _context.SaveChanges();
    }

    public void Update(Category category)
    {
        _context.Categories.Update(category);
        _context.SaveChanges();
    }

    public void Delete(Category category)
    {   
        _context.Categories.Remove(category);
        _context.SaveChanges();
    }

    public bool IsUsed(short id)
    {
        return _context.NewsArticles
            .Any(x => x.CategoryId == id);
    }

    public List<Category> Search(string keyword)
    {
        return _context.Categories
            .Where(x =>
                x.CategoryName.Contains(keyword))
            .ToList();
    }
}