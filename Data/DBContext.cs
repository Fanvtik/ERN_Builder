using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERN_Builder.Model;
using ERN_Builder.Model.Graph;
using ERN_Builder.Model.Sign;
using Microsoft.EntityFrameworkCore;


namespace ERN_Builder.Data
{
    public class DBContext : DbContext
	{
		public DBContext(DbContextOptions<DBContext> options)
		  : base(options)
		{
		}
		public DbSet<Graph> Graphes => Set<Graph>();
		public DbSet<Edge> Edges => Set<Edge>();
		public DbSet<Node> Nodes => Set<Node>();

		public DbSet<Sign> Signs => Set<Sign>();
		public DbSet<SignCategory> SignCategories => Set<SignCategory>();
		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);

			modelBuilder.Entity<Node>()
				.HasOne(n => n.Graph)
				.WithMany(g => g.Nodes)
				.HasForeignKey(n => n.GraphId)
				.OnDelete(DeleteBehavior.Cascade);

			modelBuilder.Entity<Node>()
				.HasOne(n => n.SubGraph)
				.WithMany(g => g.SubGraphNodes)
				.HasForeignKey(n => n.SubGraphId)
				.OnDelete(DeleteBehavior.Restrict);
		}
	}
}
