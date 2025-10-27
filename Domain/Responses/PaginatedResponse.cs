using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Responses;
public class PaginatedResponse : BaseResponse
{
	public int Page { get; set; } = 1;
	public int PageSize { get; set; } = 10;
	public int Total { get; set; }
}
