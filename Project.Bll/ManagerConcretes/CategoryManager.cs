using Project.Bll.ManagerInterfaces;
using Project.Dal.RepositoryInterfaces;
using Project.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Bll.ManagerConcretes
{
    public class CategoryManager(ICategoryRepository repository) : BaseManager<Category>(repository),ICategoryManager
    {
        private readonly ICategoryRepository _repository = repository;
    }
}
