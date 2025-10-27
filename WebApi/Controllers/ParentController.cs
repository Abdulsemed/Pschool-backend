
using Application.Features.Parents.Request.Commands;
using Application.Features.Parents.Request.Queries;
using Domain.DTOs.ParentsDto;
using Domain.DTOs.StudentsDto;
using Domain.Responses;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class ParentController : ControllerBase
	{
		private readonly IMediator _mediator;
		public ParentController(IMediator mediator) 
		{
			_mediator = mediator;
		}
		[HttpGet]
		[Route("GetAllParents")]
		public async Task<ActionResult<PaginatedResponse>> GetAllParents(int page=1, int pageSize=10)
		{
			var request = new GetAllParentsRequest { Page = page, PageSize = pageSize };
			var response = await _mediator.Send(request);
			return StatusCode(response.StatusCode, response);
		}

		[HttpGet]
		[Route("GetParentById")]
		public async Task<ActionResult<BaseResponse>> GetParent(Guid parentId)
		{
			var request = new GetParentRequest { ParentId = parentId };
			var response = await _mediator.Send(request);
			return StatusCode(response.StatusCode, response);
		}

		[HttpGet]
		[Route("SearchParents")]
		public async Task<ActionResult<BaseResponse>> SearchParents(string name)
		{
			var request = new SearchParentRequest { Name = name };
			var response = await _mediator.Send(request);
			return StatusCode(response.StatusCode, response);
		}

		[HttpPost]
		[Route("CreateParent")]
		public async Task<ActionResult<BaseResponse>> CreateParent(CreateParentDto createParent)
		{
			var request = new CreateParentCommand { CreateParent = createParent };
			var response = await _mediator.Send(request);
			return StatusCode(response.StatusCode, response);
		}

		[HttpPatch]
		[Route("EditParent")]
		public async Task<ActionResult<BaseResponse>> EditStudent(Guid parentId, UpdateParentDto updateParent)
		{
			var request = new UpdateParentCommand { ParentID = parentId, UpdateParent = updateParent };
			var response = await _mediator.Send(request);
			return StatusCode(response.StatusCode, response);
		}

		[HttpDelete]
		[Route("DeleteParent")]
		public async Task<ActionResult<BaseResponse>> DeleteStudent(Guid parentId)
		{
			var request = new DeleteParentCommand { ParentId = parentId };
			var response = await _mediator.Send(request);
			return StatusCode(response.StatusCode, response);
		}
	}
}
