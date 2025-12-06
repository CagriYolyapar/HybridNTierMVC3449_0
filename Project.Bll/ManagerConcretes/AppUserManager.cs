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
    public class AppUserManager(IAppUserRepository repository) : BaseManager<AppUser>(repository), IAppUserManager
    {
        private readonly IAppUserRepository _repository = repository;
      

       
       




    }
}
