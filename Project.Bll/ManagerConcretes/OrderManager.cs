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
    public class OrderManager(IOrderRepository repository) : BaseManager<Order>(repository),IOrderManager
    {
        private readonly IOrderRepository _repository = repository;
    }
}
