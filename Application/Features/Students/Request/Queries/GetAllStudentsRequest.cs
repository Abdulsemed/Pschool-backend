using Domain.Responses;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Students.Request.Queries;
public class GetAllStudentsRequest : IRequest<PaginatedResponse>
{
	public Guid? ParentId {  get; set; }
	public int PageSize { get; set; } = 10;
	public int Page { get; set; } = 1;
}
