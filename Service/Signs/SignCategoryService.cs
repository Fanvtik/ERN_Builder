using ERN_Builder.Data;
using ERN_Builder.Model.Sign;
using Microsoft.EntityFrameworkCore;

namespace ERN_Builder.Service
{
    public class SignCategoryService
    {
        private readonly DBContext _context;
        public SignCategoryService(DBContext context)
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
		public async Task AddAsync(SignCategory sign)
		{
			_context.SignCategories.Add(sign);
			await _context.SaveChangesAsync();
		}
		public async Task UpdateAsync(Sign updatedSignCategory)
		{
			var sign = await _context.SignCategories
				.FindAsync(updatedSignCategory.Id);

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
