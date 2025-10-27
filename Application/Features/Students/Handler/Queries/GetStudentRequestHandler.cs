using Application.Features.Students.Request.Queries;
using Application.Persistence;
using AutoMapper;
using Domain.DTOs.ParentsDto;
using Domain.DTOs.StudentsDto;
using Domain.Responses;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Students.Handler.Queries
{
	public class GetStudentRequestHandler : IRequestHandler<GetStudentRequest, BaseResponse>
	{

		private readonly IStudentRepository _studentRepository;
		private readonly IParentRepository _parentRepository;
		private readonly IMapper _mapper;
		public GetStudentRequestHandler(IStudentRepository studentRepository, IMapper mapper, IParentRepository parentRepository)
		{
			_studentRepository = studentRepository;
			_parentRepository = parentRepository;
			_mapper = mapper;
		}
		public async Task<BaseResponse> Handle(GetStudentRequest request, CancellationToken cancellationToken)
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
				var studentDto = _mapper.Map<GetStudentDto>(student);
				var parent = await _parentRepository.GetAsync(student.ParentId);
				studentDto.Parent = _mapper.Map<GetParentDto>(parent);
				response = new BaseResponse
				{
					StatusCode = 200,
					Success = true,
					Message = "Student fetched successfully",
					Data = studentDto
				};

			}

			return response;
		}
	}
}
