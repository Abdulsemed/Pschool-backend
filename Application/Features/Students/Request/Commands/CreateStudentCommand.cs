using Domain.DTOs.StudentsDto;
using Domain.Responses;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Students.Request.Commands;
public class CreateStudentCommand : IRequest<BaseResponse>
{
	public CreateStudentDto CreateStudent { get; set; }
}
