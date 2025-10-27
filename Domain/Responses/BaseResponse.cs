using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Responses;
public class BaseResponse
{
	public string Message { get; set; }
	public bool Success { get; set; }
	public int StatusCode { get; set; }
	public Object? Data { get; set; }
	public List<string> Errors { get; set; }
}
