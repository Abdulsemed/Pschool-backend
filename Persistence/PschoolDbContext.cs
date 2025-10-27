using Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Persistence;
public class PschoolDbContext : DbContext
{
	public PschoolDbContext(DbContextOptions<PschoolDbContext> options) : base(options)
	{
	}

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{

		modelBuilder.ApplyConfigurationsFromAssembly(typeof(PschoolDbContext).Assembly);


	}

	public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
	{
		foreach (var entry in ChangeTracker.Entries<BaseEntity>())
		{
			if (entry.State == EntityState.Added)
			{
				entry.Entity.CreatedAt = DateTime.Now;
			}

			if(entry.State == EntityState.Modified)
			{
				entry.Entity.UpdatedAt = DateTime.Now;
			}
		}

		return base.SaveChangesAsync(cancellationToken);
	}

	public DbSet<ParentModel> Parents { get; set; }
	public DbSet<StudentModel> Students { get; set; }
}
