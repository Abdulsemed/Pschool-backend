using Domain.Responses;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Students.Request;
public class DeleteStudentCommand : IRequest<BaseResponse>
{
	public Guid StudentId { get; set; }
}
