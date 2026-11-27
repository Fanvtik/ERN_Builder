using ERN_Builder.Model.Graph;
using ERN_Builder.Model.Sign;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.Msagl.Drawing;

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

			// Применяем миграции
			await db.Database.MigrateAsync();

			await SeedCategoriesAsync(db);
			await SeedSignsAsync(db);
			await SeedGraphsAsync(db);
		}

		private async Task SeedCategoriesAsync(DBContext db)
		{
			if (await db.SignCategories.AnyAsync())
				return;

			var categories = new List<SignCategory>
			{
				new() { Name = "Попереджувальні", Number = 1 },
				new() { Name = "Знаки пріоритету", Number = 2 },
				new() { Name = "Заборонні", Number = 3 },
				new() { Name = "Наказові", Number = 4 },
				new() { Name = "Інформаційно-вказівні", Number = 5 },
				new() { Name = "Знаки сервісу", Number = 6 },
				new() { Name = "Таблички", Number = 7 }
			};

			await db.SignCategories.AddRangeAsync(categories);
			await db.SaveChangesAsync();
		}

		private async Task SeedSignsAsync(DBContext db)
		{
			if (await db.Signs.AnyAsync())
				return;

			var category = await db.SignCategories
				.FirstOrDefaultAsync(c => c.Number == 2);

			if (category == null)
				return;

			var signs = new List<Sign>
			{
				new()
				{
					Name = "Головна дорога",
					Category = category,
					Description = "DESCRIPTION",
					Number = 3
				}
			};

			await db.Signs.AddRangeAsync(signs);
			await db.SaveChangesAsync();
		}

		private async Task SeedGraphsAsync(DBContext db)
		{
			db.Graphes.RemoveRange(db.Graphes);
			if (await db.Graphes.AnyAsync())
				return;

			var graph = new Model.Graph.Graph
			{
				Name = "Тестовый граф",

				Nodes = new List<Model.Graph.Node>
		{
			new() {Id="A", Label = "A", Address = "" },
			new() { Id="B", Label = "B", Address = "" },
			new() { Id="C",Label = "C", Address = "" },
			new() {Id = "D",  Label = "D", Address = "" }
		}
			};

			graph.Edges = new List<Model.Graph.Edge>
	{
		new () { Source = "A", Target = "B" },
		new() { Source = "A", Target = "C" },
		new() { Source = "B", Target = "D" },
		new() { Source = "C", Target = "D" }
	};

			db.Graphes.Add(graph);

			await db.SaveChangesAsync();
		}
	}
}