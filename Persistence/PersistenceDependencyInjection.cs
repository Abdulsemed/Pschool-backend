using Application.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Persistence.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence;
public static class PersistenceDependencyInjection
{
	public static IServiceCollection ConfigurePersitenceServices(this IServiceCollection services, IConfiguration configuration)
	{
		DotNetEnv.Env.Load("../.env");
		string connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING");
		services.AddDbContext<PschoolDbContext>(opt => opt.UseNpgsql(connectionString));
		services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
		services.AddScoped<IParentRepository, ParentRepository>();
		services.AddScoped<IStudentRepository, StudentRepository>();
		

		return services;
	}
}
