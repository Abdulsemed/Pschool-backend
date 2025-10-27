using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTOs.ParentsDto;

public class CreateParentDto
{
	[Required]
	public string FirstName { get; set; }
	[Required]
	public string LastName { get; set; }
	public string? Username { get; set; }
	public string? HomeAddress { get; set; }
	public string? Phone1 { get; set; }
	public string? WorkPhone { get; set; }
	public string? HomePhone { get; set; }
}
