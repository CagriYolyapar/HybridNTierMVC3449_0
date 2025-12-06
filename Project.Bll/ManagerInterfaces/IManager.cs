using Project.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Bll.ManagerInterfaces
{

    //Manager'lar sadece iş akışı ile ilgilenen yapılardır...UI sadece bu yapılara ulasabilecektir...Zaten baska yapıyı kullanması Encapsulation'i bozar ve BLL'in bypass edilerek istenmeyen bir şekilde DAL'a ulasım saglanmasına neden olur.
    public interface IManager<T> where T:BaseEntity
    {
        //BL for Queries

        Task<List<T>> GetAllAsync();
        List<T> GetActives();
        List<T> GetPassives();
        List<T> GetUpdateds();
        Task<T> GetByIdAsync(int id);

        //BL for Commands
        Task CreateAsync(T entity); 
        Task UpdateAsync(T entity);
        Task<string> SoftDeleteAsync(int id);
        Task<string> HardDeleteAsync(int id);
    }
}
