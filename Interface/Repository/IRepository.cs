using ERN_Builder.Model.Sign;
using ERN_Builder.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERN_Builder.Interface.Repository
{
    public interface IRepository<T>
    {
        public Task<List<T>> GetAllAsync();
        public Task<T?> GetByIdAsync(int id);
        public Task AddAsync(T entity);
        public Task UpdateAsync(T updatedEntity);
        public Task DeleteAsync(int id);
    }
}
