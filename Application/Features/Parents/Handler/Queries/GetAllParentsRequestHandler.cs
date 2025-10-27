using Application.Features.Parents.Request.Queries;
using Application.Persistence;
using AutoMapper;
using Domain.DTOs.ParentsDto;
using Domain.Responses;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Parents.Handler.Queries;
public class GetAllParentsRequestHandler : IRequestHandler<GetAllParentsRequest, PaginatedResponse>
{
	private readonly IParentRepository _parentRepository;
	private readonly IMapper _mapper;
	public GetAllParentsRequestHandler(IParentRepository parentRepository, IMapper mapper)
	{
		_parentRepository = parentRepository;
		_mapper = mapper;
	}
	public async Task<PaginatedResponse> Handle(GetAllParentsRequest request, CancellationToken cancellationToken)
	{
		var parents = await _parentRepository.GetPaginatedAsync(request.Page, request.PageSize);
		int total = await _parentRepository.CountAsync();
		PaginatedResponse response;
		var parentsDto = _mapper.Map<List<GetAllParentsDto>>(parents);

		response = new PaginatedResponse
		{
			Data = parentsDto,
			StatusCode = 200,
			Message = "Parents fetched successfully",
			Success = true,
			Page = request.Page,
			PageSize = request.PageSize,
			Total = total
		};

		return response;
	}
}
