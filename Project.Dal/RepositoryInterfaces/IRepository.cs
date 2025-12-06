using Project.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Project.Dal.RepositoryInterfaces
{
    //Asenkron metotlar her zaman async keyword'u ile işaretlenmeli ve eger geriye döndürmüyorlarsa sadece Task tipinde dönüs yapmalı geriye deger döndürüyorlarsa da generic Task tipinde döndürecekleri degeri generic olarak tanımlamalıdırlar


    public interface IRepository<T> where T:BaseEntity
    {
        //Queries
        Task<List<T>> GetAllAsync();
        Task<T> GetByIdAsync(int id);
        IQueryable<T> Where(Expression<Func<T, bool>> exp);

        //Commands
        Task CreateAsync(T entity);
        Task DeleteAsync(T entity);
        Task UpdateAsync(T originalEntity, T newEntity);
        Task<int> SaveChangesAsync();
    }
}
