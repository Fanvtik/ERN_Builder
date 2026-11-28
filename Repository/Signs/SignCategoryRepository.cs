using ERN_Builder.Data;
using ERN_Builder.Interface.Repository;
using ERN_Builder.Model.Sign;
using Microsoft.EntityFrameworkCore;

namespace ERN_Builder.Service
{
    public class SignCategoryRepository:ISignCategoryRepository
    {
        private readonly DBContext _context;
        public SignCategoryRepository(DBContext context)
        {
            _context = context; 
        }
        public async Task<List<SignCategory>> GetAllAsync()
        {
            return await _context.SignCategories.AsNoTracking().ToListAsync();
        }
		public async Task<SignCategory?> GetByIdAsync(int id)
		{
			return await _context.SignCategories.FirstOrDefaultAsync(x => x.Id == id);
		}
		public async Task AddAsync(SignCategory entity)
		{
			_context.SignCategories.Add(entity);
			await _context.SaveChangesAsync();
		}
		public async Task UpdateAsync(SignCategory updatedEntity)
		{
			var sign = await _context.SignCategories
				.FindAsync(updatedEntity.Id);

			if (sign is null)
				throw new NullReferenceException(nameof(sign));

			await _context.SaveChangesAsync();
		}
		public async Task DeleteAsync(int id)
		{
			var sign = await _context.SignCategories
				.FindAsync(id);

			if (sign is null)
				throw new NullReferenceException(nameof(sign));

			_context.SignCategories.Remove(sign);
			await _context.SaveChangesAsync();
		}
	}
}
