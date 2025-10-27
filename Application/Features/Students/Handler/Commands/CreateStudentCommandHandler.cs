using Application.Features.Students.Request.Commands;
using Application.Persistence;
using AutoMapper;
using Domain.Models;
using Domain.Responses;
using MediatR;

namespace Application.Features.Students.Handler.Commands;
public class CreateStudentCommandHandler : IRequestHandler<CreateStudentCommand, BaseResponse>
{
	private readonly IStudentRepository _studentRepository;
	private readonly IParentRepository _parentRepository;
	private readonly IMapper _mapper;
	public CreateStudentCommandHandler(IStudentRepository studentRepository, IMapper mapper, IParentRepository parentRepository)
	{
		_studentRepository = studentRepository;
		_parentRepository = parentRepository;
		_mapper = mapper;
	}
	public async Task<BaseResponse> Handle(CreateStudentCommand request, CancellationToken cancellationToken)
	{
		BaseResponse response;
		var studentDto = _mapper.Map<StudentModel>(request.CreateStudent);
		var parent = await _parentRepository.GetAsync(studentDto.ParentId);
		if(parent ==null)
		{
			response = new BaseResponse
			{
				StatusCode = 400,
				Message = "Student creation failed",
				Success = false,
				Errors = ["parent is not found"]
			};
		}
		else
		{
			parent.Children += 1;
			await _parentRepository.Update(parent);
			await _studentRepository.Add(studentDto);

			response = new BaseResponse
			{
				Message = "Student created successfully",
				StatusCode = 201,
				Success = true,
			};

		}

		return response;
	}
}
