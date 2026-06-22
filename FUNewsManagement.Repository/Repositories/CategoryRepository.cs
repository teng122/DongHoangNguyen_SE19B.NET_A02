using FUNewsManagement.DataAccess.DAO;
using FUNewsManagement.DataAccess.Models;
using FUNewsManagement.Repository.Interfaces;

namespace FUNewsManagement.Repository.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly CategoryDAO _dao;

    public CategoryRepository(CategoryDAO dao)
    {
        _dao = dao;
    }

    public List<Category> GetAll()
    {
        return _dao.GetAll();
    }

    public Category? GetById(short id)
    {
        return _dao.GetById(id);
    }

    public void Add(Category category)
    {
        _dao.Add(category);
    }

    public void Update(Category category)
    {
        _dao.Update(category);
    }

    public void Delete(short id)
    {
        if (_dao.IsUsed(id))
        {
            throw new Exception(
                "Cannot delete category because it is used by 1 or more news articles.");
        }

        var category = _dao.GetById(id);

        if (category != null)
        {
            _dao.Delete(category);
        }
    }
}
