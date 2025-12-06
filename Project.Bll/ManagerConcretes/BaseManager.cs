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
    public abstract class BaseManager<T> : IManager<T> where T : BaseEntity
    {

        private readonly IRepository<T> _repository;

        protected BaseManager(IRepository<T> repository)
        {
            _repository = repository;
        }

        public async Task CreateAsync(T entity)
        {
            entity.CreatedDate = DateTime.Now;
            entity.Status = Entities.Enums.DataStatus.Inserted;

            await _repository.CreateAsync(entity);
        }

        public List<T> GetActives()
        {
            return _repository.Where(x => x.Status != Entities.Enums.DataStatus.Deleted).ToList();
        }

        public async Task<List<T>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<T> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public List<T> GetPassives()
        {
            return _repository.Where(x => x.Status == Entities.Enums.DataStatus.Deleted).ToList();
        }

        public List<T> GetUpdateds()
        {
            return _repository.Where(x => x.Status == Entities.Enums.DataStatus.Updated).ToList();
        }

        public async Task<string> HardDeleteAsync(int id)
        {
            T entity = await GetValue(id);
            if (entity == null || entity.Status != Entities.Enums.DataStatus.Deleted) return "Sadece pasif durumda olan ve bulunabilen veriler silinebilir";
            await _repository.DeleteAsync(entity);
            return $"{id} id'sine sahip veri silindi";
        }

        public async Task<string> SoftDeleteAsync(int id)
        {
            T entity = await GetValue(id);
            if (entity == null || entity.Status == Entities.Enums.DataStatus.Deleted) return "Veri ya bulunamadı ya da zaten pasif";
            entity.DeletedDate = DateTime.Now;
            entity.Status = Entities.Enums.DataStatus.Deleted;
            await _repository.SaveChangesAsync();
            return $"{id} id'sine sahip veri pasife çekildi";
            
        }

        public async Task UpdateAsync(T entity)
        {
            T originalEntity = await GetValue(entity.Id);
            if (originalEntity == null) throw new Exception("Güncellenmek istenen veri ortada yok");
            entity.UpdatedDate = DateTime.Now;
            entity.Status = Entities.Enums.DataStatus.Updated;
            await _repository.UpdateAsync(originalEntity, entity);
        }

        private async Task<T> GetValue(int id)
        {
            return await _repository.GetByIdAsync(id);
        }
    }
}
