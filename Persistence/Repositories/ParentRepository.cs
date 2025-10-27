using Application.Persistence;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Repositories;
public class ParentRepository : GenericRepository<ParentModel>, IParentRepository
{
	private PschoolDbContext _context;
	public ParentRepository(PschoolDbContext pschoolDbContext) : base(pschoolDbContext)
	{
		_context = pschoolDbContext;
	}

	public async Task<List<ParentModel>> SearchParentsByName(string name)
	{
		var parents = await _context.Parents.Where(parent => parent.FirstName.ToLower().Contains(name.ToLower()) || parent.LastName.ToLower().Contains(name.ToLower())).Distinct().ToListAsync();
		return parents;
	}
}
