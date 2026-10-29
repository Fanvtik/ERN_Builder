using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERN_Builder.Model;
using Microsoft.EntityFrameworkCore;


namespace ERN_Builder.Data
{
	 public class DBContext : DbContext
	{
		public DBContext(DbContextOptions<DBContext> options)
		  : base(options)
		{
		}
		public DbSet<Sign> Signs => Set<Sign>();
		public DbSet<AdditionalSign> AdditionalSigns => Set<AdditionalSign>();
		public DbSet<SignCategory> SignCategories => Set<SignCategory>();
	}
}
