using ERN_Builder.Data;
using ERN_Builder.Model;
using Microsoft.EntityFrameworkCore;
namespace ERN_Builder.Services
{
	public class SignService
	{
		private readonly DBContext _context;
		public SignService(DBContext context)
		{
			_context = context;
		}
		public async Task<List<Sign>> GetAllAsync()
		{
			return await _context.Signs.AsNoTracking().ToListAsync();
		}
		public async Task<Sign?> GetById(int id)
		{
			return await _context.Signs.FirstOrDefaultAsync(x => x.Id == id);
		}
		public async Task AddAsync(Sign sign)
		{
			_context.Signs.Add(sign);
			await _context.SaveChangesAsync();
		}
		public async Task UpdateAsync(Sign updatedSign)
		{
			var sign = await _context.Signs
				.FindAsync(updatedSign.Id);

			if (sign is null)
				throw new NullReferenceException(nameof(sign));


			await _context.SaveChangesAsync();
		}
		public async Task DeleteAsync(int id)
		{
			var sign = await _context.Signs
				.FindAsync(id);

			if (sign is null)
				throw new NullReferenceException(nameof(sign));

			_context.Signs.Remove(sign);
			await _context.SaveChangesAsync();
		}
	}
}

