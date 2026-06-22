using FUNewsManagement.DataAccess.Models;
using FUNewsManagement.Repository.Interfaces;
using FUNewsManagement.Service.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FUNewsManagement.Service.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repository;

    public CategoryService(ICategoryRepository repository)
    {
        _repository = repository;
    }

    public List<Category> GetAll()
    {
        return _repository.GetAll();
    }

    public Category? GetById(short id)
    {
        return _repository.GetById(id);
    }

    public void Add(Category category)
    {
        _repository.Add(category);
    }

    public void Update(Category category)
    {
        _repository.Update(category);
    }

    public void Delete(short id)
    {
        _repository.Delete(id);
    }
}