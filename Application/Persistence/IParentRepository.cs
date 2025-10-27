using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Persistence;
public interface IParentRepository : IGenericRepository<ParentModel>
{
	public Task<List<ParentModel>> SearchParentsByName(string name);
}
