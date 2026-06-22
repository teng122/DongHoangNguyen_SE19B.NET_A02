using FUNewsManagement.DataAccess.Models;
using FUNewsManagement.Repository.Interfaces;
using FUNewsManagement.Service.Interfaces;

namespace FUNewsManagement.Service.Services;
    public class TagService : ITagService
    {
        private readonly ITagRepository _tagRepository;

        public TagService(ITagRepository tagRepository)
        {
            _tagRepository = tagRepository;
        }

        public List<Tag> GetAllTags()
        {
            return _tagRepository.GetAllTags();
        }
    }
