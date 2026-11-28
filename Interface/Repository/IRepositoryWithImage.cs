using ERN_Builder.Model.Sign;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERN_Builder.Interface.Repository
{
    public interface IRepositoryWithImage<T>
    {
        public Task<List<T>> GetAllAsync();
        public Task<T?> GetByIdAsync(int id);
        public Task AddAsync(T entity, string? imagePath = null);
        public Task UpdateAsync(T updatedEntity, string? newImagePath = null);
        public Task DeleteAsync(int id);
    }
}
