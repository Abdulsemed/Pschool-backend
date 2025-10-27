using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTOs.StudentsDto;
public class UpdateStudentDto
{
	[Required]
	public string FirstName { get; set; }
	[Required]
	public string LastName { get; set; }
	[Range(3, 100)]
	public int Age { get; set; }
	[RegularExpression("Male|Female", ErrorMessage = "Invalid gender entered")]
	public string Gender { get; set; }
	[Required]
	public Guid ParentId { get; set; }
}
