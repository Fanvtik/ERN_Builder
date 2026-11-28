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
			
			if (await db.Graphes.AnyAsync())
				return;

			var graphs = new List<Model.Graph.Graph>
	{
        // 1. Простой граф
        new()
		{
			Name = "Тест 1 - Простой граф",
			Nodes = new()
			{
				new() { VertexId = "A", Label = "A" },
				new() { VertexId = "B", Label = "B" },
				new() { VertexId = "C", Label = "C" },
				new() { VertexId = "D", Label = "D" }
			},
			Edges = new()
			{
				new() { Source = "A", Target = "B", Weight = 2, Capacity = 10 },
				new() { Source = "A", Target = "C", Weight = 5, Capacity = 10 },
				new() { Source = "B", Target = "D", Weight = 3, Capacity = 10 },
				new() { Source = "C", Target = "D", Weight = 1, Capacity = 10 }
			}
		},

        // 2. Несколько маршрутов
        new()
		{
			Name = "Тест 2 - Выбор кратчайшего маршрута",
			Nodes = new()
			{
				new() { VertexId = "A", Label = "A" },
				new() { VertexId = "B", Label = "B" },
				new() { VertexId = "C", Label = "C" },
				new() { VertexId = "D", Label = "D" },
				new() { VertexId = "E", Label = "E" }
			},
			Edges = new()
			{
				new() { Source = "A", Target = "B", Weight = 10, Capacity = 10 },
				new() { Source = "A", Target = "C", Weight = 2, Capacity = 10 },
				new() { Source = "C", Target = "B", Weight = 1, Capacity = 10 },
				new() { Source = "B", Target = "D", Weight = 2, Capacity = 10 },
				new() { Source = "C", Target = "D", Weight = 10, Capacity = 10 },
				new() { Source = "D", Target = "E", Weight = 3, Capacity = 10 }
			}
		},

        // 3. Граф с циклом
        new()
		{
			Name = "Тест 3 - Циклический граф",
			Nodes = new()
			{
				new() { VertexId = "A", Label = "A" },
				new() { VertexId = "B", Label = "B" },
				new() { VertexId = "C", Label = "C" },
				new() { VertexId = "D", Label = "D" },
				new() { VertexId = "E", Label = "E" }
			},
			Edges = new()
			{
				new() { Source = "A", Target = "B", Weight = 2, Capacity = 10 },
				new() { Source = "B", Target = "C", Weight = 3, Capacity = 10 },
				new() { Source = "C", Target = "A", Weight = 4, Capacity = 10 },
				new() { Source = "B", Target = "D", Weight = 5, Capacity = 10 },
				new() { Source = "C", Target = "D", Weight = 2, Capacity = 10 },
				new() { Source = "D", Target = "E", Weight = 1, Capacity = 10 }
			}
		},

        // 4. Граф для максимального потока
        new()
		{
			Name = "Тест 4 - Максимальный поток",
			Nodes = new()
			{
				new() { VertexId = "S", Label = "S" },
				new() { VertexId = "A", Label = "A" },
				new() { VertexId = "B", Label = "B" },
				new() { VertexId = "T", Label = "T" }
			},
			Edges = new()
			{
				new() { Source = "S", Target = "A", Weight = 1, Capacity = 10 },
				new() { Source = "S", Target = "B", Weight = 1, Capacity = 10 },
				new() { Source = "A", Target = "B", Weight = 1, Capacity = 2 },
				new() { Source = "A", Target = "T", Weight = 1, Capacity = 10 },
				new() { Source = "B", Target = "T", Weight = 1, Capacity = 10 }
			}
		},

        // 5. Несвязный граф
        new()
		{
			Name = "Тест 5 - Несвязный граф",
			Nodes = new()
			{
				new() { VertexId = "A", Label = "A" },
				new() { VertexId = "B", Label = "B" },
				new() { VertexId = "C", Label = "C" },
				new() { VertexId = "D", Label = "D" }
			},
			Edges = new()
			{
				new() { Source = "A", Target = "B", Weight = 5, Capacity = 10 },
				new() { Source = "C", Target = "D", Weight = 2, Capacity = 10 }
			}
		}
	};

			db.Graphes.AddRange(graphs);

			await db.SaveChangesAsync();
		}

	}
}