using FUNewsManagement.DataAccess.Models;
using System.Collections.Generic;

namespace FUNewsManagement.Repository.Interfaces;
    public interface ITagRepository
    {
        List<Tag> GetAllTags();
    }
