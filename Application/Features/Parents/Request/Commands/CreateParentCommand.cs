using Domain.DTOs.ParentsDto;
using Domain.Responses;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Parents.Request.Commands;
public class CreateParentCommand : IRequest<BaseResponse>
{
	public CreateParentDto CreateParent { get; set; }
}
