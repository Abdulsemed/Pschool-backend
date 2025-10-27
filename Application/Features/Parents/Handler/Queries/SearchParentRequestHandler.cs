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
public class SearchParentRequestHandler : IRequestHandler<SearchParentRequest, BaseResponse>
{
	private readonly IParentRepository _parentRepository;
	private readonly IMapper _mapper;
	public SearchParentRequestHandler(IParentRepository parentRepository, IMapper mapper)
	{
		_parentRepository = parentRepository;
		_mapper = mapper;
	}
	public async Task<BaseResponse> Handle(SearchParentRequest request, CancellationToken cancellationToken)
	{
		var parents = await _parentRepository.SearchParentsByName(request.Name);
		BaseResponse response;
		var parentsDto = _mapper.Map<List<GetAllParentsDto>>(parents);
		response = new BaseResponse
		{
			StatusCode = 200,
			Success = true,
			Message = "parents fetched successfully",
			Data = parentsDto
		};

		return response;
	}
}
