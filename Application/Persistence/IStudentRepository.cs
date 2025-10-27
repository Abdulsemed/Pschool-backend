using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Persistence;
public interface IStudentRepository : IGenericRepository<StudentModel>
{
	public Task<(List<StudentModel>, int)> GetStudentsByParent(Guid parentId, int page, int pageSize);
}
