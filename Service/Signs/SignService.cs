using AutoMapper;
using ERN_Builder.Data;
using ERN_Builder.Model.Sign;
using Microsoft.EntityFrameworkCore;
namespace ERN_Builder.Service
{
    public class SignService
	{
		private readonly DBContext _context;
		readonly IMapper _mapper;
		public SignService(DBContext context, IMapper mapper)
		{
			_context = context;
			_mapper = mapper;
		}
		public async Task<List<Sign>> GetAllAsync()
		{
			return await _context.Signs.AsNoTracking().ToListAsync();
		}
		public async Task<Sign?> GetByIdAsync(int id)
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
		.FirstOrDefaultAsync(s => s.Id == updatedSign.Id);

			if (sign is null)
				throw new NullReferenceException(nameof(sign));
			
			_mapper.Map(updatedSign, sign);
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

