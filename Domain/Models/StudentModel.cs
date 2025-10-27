using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models;

public class StudentModel : BaseEntity
{
	public string FirstName { get; set; }
	public string LastName { get; set; }
	public int Age { get; set; }
	public string Gender { get; set; }
	public Guid ParentId { get; set; }
	public ParentModel? Parent { get; set; }
}
