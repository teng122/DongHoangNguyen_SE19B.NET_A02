using FUNewsManagement.DataAccess.Models;

namespace FUNewsManagement.Repository.Interfaces;

public interface ICategoryRepository
{
    List<Category> GetAll();

    Category? GetById(short id);

    void Add(Category category);

    void Update(Category category);

    void Delete(short id);
}