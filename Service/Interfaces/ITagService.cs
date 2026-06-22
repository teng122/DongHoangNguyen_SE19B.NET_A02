using FUNewsManagement.DataAccess.Models;
using System.Collections.Generic;

namespace FUNewsManagement.Service.Interfaces;
    public interface ITagService
    {
        List<Tag> GetAllTags();
    }
