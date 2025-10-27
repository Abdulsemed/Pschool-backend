using Application.Features.Students.Request.Commands;
using Application.Persistence;
using AutoMapper;
using Domain.Responses;
using MediatR;

namespace Application.Features.Students.Handler.Commands;
public class UpdateStudentCommandHandler : IRequestHandler<UpdateStudentCommand, BaseResponse>
{
	private readonly IStudentRepository _studentRepository;
	private readonly IParentRepository _parentRepository;
	private readonly IMapper _mapper;
	public UpdateStudentCommandHandler(IStudentRepository studentRepository, IMapper mapper, IParentRepository parentRepository)
	{
		_studentRepository = studentRepository;
		_parentRepository = parentRepository;
		_mapper = mapper;
	}
	public async Task<BaseResponse> Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
	{
		BaseResponse response;
		var student = await _studentRepository.GetAsync(request.StudentId);
		if (student == null)
		{
			response = new BaseResponse
			{
				StatusCode = 404,
				Success = false,
				Message = "Student not found",
				Errors = new List<string>() { "Student id not found" }
			};
		}
		else
		{

			var previousParent = await _parentRepository.GetAsync(student.ParentId);
			if(previousParent == null)
			{
				response = new BaseResponse
				{
					Success = false,
					Message = "Student update failed",
					StatusCode = 400,
					Errors = ["Parent not found"]
				};
			}
			else
			{
				if(request.UpdateStudent.ParentId != student.ParentId)
				{
					var newParent = await _parentRepository.GetAsync(request.UpdateStudent.ParentId);
					previousParent.Children -= 1;
					newParent.Children += 1;

				}
				_mapper.Map(request.UpdateStudent, student);
				await _studentRepository.Update(student);

				response = new BaseResponse
				{
					Message = "Student updated successfully",
					StatusCode = 200,
					Success = true,
					Data = student
				};

			}

		}

		return response;
	}
}
