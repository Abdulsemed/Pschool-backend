using Application.Features.Students.Request.Queries;
using Application.Persistence;
using AutoMapper;
using Domain.DTOs.StudentsDto;
using Domain.Models;
using Domain.Responses;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Students.Handler.Queries;
public class GetAllStudentsRequestHandler : IRequestHandler<GetAllStudentsRequest, PaginatedResponse>
{

	private readonly IStudentRepository _studentRepository;
	private readonly IMapper _mapper;
	public GetAllStudentsRequestHandler(IStudentRepository studentRepository, IMapper mapper)
	{
		_studentRepository = studentRepository;
		_mapper = mapper;
	}
	public async Task<PaginatedResponse> Handle(GetAllStudentsRequest request, CancellationToken cancellationToken)
	{
		IEnumerable<StudentModel> students;
		PaginatedResponse response;
		int total;
		if(request.ParentId != null)
		{
			(students,total) = await _studentRepository.GetStudentsByParent((Guid)request.ParentId, request.Page, request.PageSize);
		}
		else
		{

			students = await _studentRepository.GetPaginatedAsync(request.Page, request.PageSize);
			total = await _studentRepository.CountAsync();
		}

		var studentsDto = _mapper.Map<List<GetAllStudentsDto>>(students);

		response = new PaginatedResponse
		{
			StatusCode = 200,
			Success = true,
			Message = "Student fetched successfully",
			Data = studentsDto,
			Page = request.Page,
			PageSize = request.PageSize,
			Total = total
		};

		return response;
		

	}
	
}
