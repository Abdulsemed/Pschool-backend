using Domain.DTOs.ParentsDto;
using Domain.Responses;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Parents.Request.Commands;
public class UpdateParentCommand : IRequest<BaseResponse>
{
	public UpdateParentDto UpdateParent { get; set; }
	public Guid ParentID { get; set; }
}
