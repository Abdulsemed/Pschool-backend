using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTOs.StudentsDto;
public class CreateStudentDto
{
	public string FirstName { get; set; }
	public string LastName { get; set; }
	public int Age { get; set; }
	public string Gender { get; set; }
	public Guid ParentId { get; set; }
}
