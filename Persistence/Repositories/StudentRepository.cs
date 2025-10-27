
using Application.Persistence;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories;
public class StudentRepository : GenericRepository<StudentModel>, IStudentRepository
{
	private PschoolDbContext _context;
	public StudentRepository(PschoolDbContext pschoolDbContext) : base(pschoolDbContext)
	{
		_context = pschoolDbContext;
	}

	public async Task<(List<StudentModel>, int)> GetStudentsByParent(Guid parentId, int page, int pageSize)
	{
		var query =  _context.Students.Where(student => student.ParentId == parentId);
		int total = await query.CountAsync();
		var students = await query.Skip((page-1)*pageSize).Take(pageSize).ToListAsync();
		return (students,total);
	}
}
