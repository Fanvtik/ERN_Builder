using System;
using System.IO;
using ERN_Builder.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ERN_Builder.Data
{
	public class DBContextFactory
		: IDesignTimeDbContextFactory<DBContext>
	{
		public DBContext CreateDbContext(string[] args)
		{
			string folder = Path.Combine(
				Environment.GetFolderPath(
					Environment.SpecialFolder.LocalApplicationData),
				"ERN_Builder");

			Directory.CreateDirectory(folder);

			string dbPath = Path.Combine(folder, "RNE.db");

			var options = new DbContextOptionsBuilder<DBContext>()
				.UseSqlite($"Data Source={dbPath}")
				.Options;

			return new DBContext(options);
		}
	}
}