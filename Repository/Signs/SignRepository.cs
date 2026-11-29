using ERN_Builder.Data;
using ERN_Builder.Interface.Repository;
using ERN_Builder.Model.Sign;
using Microsoft.EntityFrameworkCore;
namespace ERN_Builder.Service
{
    public class SignRepository:ISignRepository
	{
		private readonly DBContext _context;
		private readonly IImageRepository _imageService;

		public SignRepository(DBContext context, IImageRepository imageService)
		{
			_context = context;
			_imageService = imageService;
		}
		public async Task<List<Sign>> GetAllAsync()
		{
			return await _context.Signs
				.Include(s => s.Category)
				.AsNoTracking()
				.ToListAsync();
		}
		public async Task<Sign?> GetByIdAsync(int id)
		{
			return await _context.Signs
				.AsNoTracking()
				.FirstOrDefaultAsync(s => s.Id == id);
		}
		public async Task AddAsync(Sign sign, string? imagePath = null)
		{
			await _context.Signs.AddAsync(sign);
			await _context.SaveChangesAsync();

			if (!string.IsNullOrWhiteSpace(imagePath))
			{
				sign.ImagePath = _imageService.SaveImage(
					imagePath);

				await _context.SaveChangesAsync();
			}
		}
		public async Task UpdateAsync(Sign updatedSign, string? newImagePath = null)
		{
			var sign = await _context.Signs
				.FirstOrDefaultAsync(s => s.Id == updatedSign.Id);

			if (sign is null)
				throw new NullReferenceException(nameof(sign));

			string? oldImagePath = sign.ImagePath;
			string? savedImagePath = null;

			try
			{
				if (!string.IsNullOrWhiteSpace(newImagePath))
				{
					savedImagePath = _imageService.SaveImage(newImagePath);
				}

				sign.Name = updatedSign.Name;
				sign.Description = updatedSign.Description;
				sign.Number = updatedSign.Number;
				sign.CategoryId = updatedSign.CategoryId;

				if (savedImagePath != null)
					sign.ImagePath = savedImagePath;

				await _context.SaveChangesAsync();

				if (savedImagePath != null)
					_imageService.DeleteImage(oldImagePath);
			}
			catch
			{
				if (savedImagePath != null)
					_imageService.DeleteImage(savedImagePath);

				throw;
			}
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
		public async Task UpdateNodeSignsAsync(int nodeId, IEnumerable<int> signIds)
		{
			var node = await _context.Nodes
				.Include(n => n.Signs)
				.FirstOrDefaultAsync(n => n.Id == nodeId);

			if (node == null)
				throw new Exception("Вершину не знайдено");

			var ids = signIds.Distinct().ToList();

			var signs = await _context.Signs
				.Where(s => ids.Contains(s.Id))
				.ToListAsync();

			node.Signs.Clear();

			foreach (var sign in signs)
				node.Signs.Add(sign);

			await _context.SaveChangesAsync();
		}
	}
}

