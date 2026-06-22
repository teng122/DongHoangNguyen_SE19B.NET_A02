using FUNewsManagement.DataAccess.Models;

namespace FUNewsManagement.Service.Interfaces;

public interface ICategoryService
{
    List<Category> GetAll();

    Category? GetById(short id);

    void Add(Category category);

    void Update(Category category);

    void Delete(short id);
}