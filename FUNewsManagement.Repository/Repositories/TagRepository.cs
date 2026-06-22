using FUNewsManagement.DataAccess.DAO;
using FUNewsManagement.DataAccess.Models;
using FUNewsManagement.Repository.Interfaces;

namespace FUNewsManagement.Repository.Repositories;

public class TagRepository : ITagRepository
{
    private readonly FUNewsManagementContext _context;

    public TagRepository(FUNewsManagementContext context)
    {
        _context = context;
    }

    public List<Tag> GetAllTags()
    {
        return _context.Tags.ToList();
    }

}
