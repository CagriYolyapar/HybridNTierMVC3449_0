using Project.Dal.ContextClasses;
using Project.Dal.RepositoryInterfaces;
using Project.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Dal.RepositoryConcretes
{
    public class AppUserProfileRepository(MyContext context) : BaseRepository<AppUserProfile>(context),IAppUserProfileRepository
    {
    }
}
