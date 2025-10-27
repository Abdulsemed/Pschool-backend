using Application.Features.Students.Request;
using Application.Features.Students.Request.Commands;
using Application.Features.Students.Request.Queries;
using Domain.DTOs.StudentsDto;
using Domain.Responses;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class StudentController : ControllerBase
	{
		private readonly IMediator _mediator;
		public StudentController(IMediator mediator) 
		{
			_mediator = mediator;
		}
		[HttpGet]
		[Route("GetAllStudents")]
		public async Task<ActionResult<PaginatedResponse>> GetAllStudents(Guid? parentId, int page=1, int pageSize=10)
		{
			var request = new GetAllStudentsRequest { Page = page, PageSize = pageSize, ParentId = parentId };
			var response = await _mediator.Send(request);
			return StatusCode(response.StatusCode, response);
		}

		[HttpGet]
		[Route("GetStudentById")]
		public async Task<ActionResult<BaseResponse>> GetStudent(Guid studentId)
		{
			var request = new GetStudentRequest { StudentId = studentId };
			var response = await _mediator.Send(request);
			return StatusCode(response.StatusCode, response);
		}

		[HttpPost]
		[Route("CreateStudent")]
		public async Task<ActionResult<BaseResponse>> CreateStudent(CreateStudentDto createStudent)
		{
			var request = new CreateStudentCommand { CreateStudent = createStudent };
			var response = await _mediator.Send(request);
			return StatusCode(response.StatusCode, response);
		}

		[HttpPatch]
		[Route("EditStudent")]
		public async Task<ActionResult<BaseResponse>> EditStudent(Guid StudentId, UpdateStudentDto updateStudent)
		{
			var request = new UpdateStudentCommand { StudentId = StudentId, UpdateStudent = updateStudent };
			var response = await _mediator.Send(request);
			return StatusCode(response.StatusCode, response);
		}

		[HttpDelete]
		[Route("DeleteStudent")]
		public async Task<ActionResult<BaseResponse>> DeleteStudent(Guid studentId)
		{
			var request = new DeleteStudentCommand {StudentId = studentId};
			var response = await _mediator.Send(request);
			return StatusCode(response.StatusCode, response);
		}

		
	}
}
