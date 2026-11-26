using ERN_Builder.Model.Sign;
using Microsoft.EntityFrameworkCore;

namespace ERN_Builder.Data
{
    public class DataSeeder
	{
		private readonly IDbContextFactory<DBContext> _factory;

		public DataSeeder(IDbContextFactory<DBContext> factory)
		{
			_factory = factory;
		}

		public async Task SeedAsync()
		{
			await using var db = await _factory.CreateDbContextAsync();

			// Применяем неприменённые миграции
			await db.Database.MigrateAsync();

			// Если категории уже есть, ничего не делаем
			if (await db.SignCategories.AnyAsync()&& await db.Signs.AnyAsync())
				return;

			var categories = new List<SignCategory>
		{
			new() { Name = "Попереджувальні",Number=1 },
			new() { Name = "Знаки пріоритету",Number=2 },
			new() { Name = "Заборонні",Number=3 },
			new() { Name = "Наказові",Number=4 },
			new() { Name = "Інформаційно-вказівні",Number=5 },
			new() { Name = "Знаки сервісу",Number=6 },
			new() { Name = "Таблички",Number=7 },
		};
			var signs = new List<Sign>
		{
			new() { Name = "Головна дорога",Category=categories[1],Description="DESCRIPTION",Number=3 },
		
		};
			await db.SignCategories.AddRangeAsync(categories);
			await db.Signs.AddRangeAsync(signs);
			await db.SaveChangesAsync();
		}
	}
}
