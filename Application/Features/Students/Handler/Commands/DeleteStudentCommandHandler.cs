using Application.Features.Parents.Request.Commands;
using Application.Features.Students.Request;
using Application.Persistence;
using AutoMapper;
using Domain.DTOs.StudentsDto;
using Domain.Responses;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Students.Handler.Commands;
public class DeleteStudentCommandHandler : IRequestHandler<DeleteStudentCommand, BaseResponse>
{
	private readonly IStudentRepository _studentRepository;
	private readonly IParentRepository _parentRepository;
	private readonly IMapper _mapper;
	public DeleteStudentCommandHandler(IStudentRepository studentRepository, IMapper mapper, IParentRepository parentRepository)
	{
		_studentRepository = studentRepository;
		_parentRepository = parentRepository;
		_mapper = mapper;
	}
	public async Task<BaseResponse> Handle(DeleteStudentCommand request, CancellationToken cancellationToken)
	{
		var student = await _studentRepository.GetAsync(request.StudentId);
		BaseResponse response;
		if (student == null)
		{
			response = new BaseResponse
			{
				StatusCode = 404,
				Success = false,
				Message = "Student not found",
				Errors = new List<string>() { "Student with Id not found" }
			};
		}
		else
		{
			var parent = await _parentRepository.GetAsync(student.ParentId);
			parent.Children -= 1;
			await _parentRepository.Update(parent);
			await _studentRepository.Delete(student);
			response = new BaseResponse
			{
				StatusCode = 200,
				Success = true,
				Message = "Student removed successfully"
			};

		}

		return response;
	}
}
