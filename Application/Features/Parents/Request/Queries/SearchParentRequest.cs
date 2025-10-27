using Domain.Responses;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Parents.Request.Queries;
public class SearchParentRequest : IRequest<BaseResponse>
{
	public string Name { get; set; }
}
