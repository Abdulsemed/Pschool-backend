using Application.Features.Parents.Request.Queries;
using Application.Persistence;
using AutoMapper;
using Domain.DTOs.ParentsDto;
using Domain.Responses;
using MediatR;

namespace Application.Features.Parents.Handler.Queries;
public class GetParentRequestHandler : IRequestHandler<GetParentRequest, BaseResponse>
{
	private readonly IParentRepository _parentRepository;
	private readonly IMapper _mapper;
	public GetParentRequestHandler(IParentRepository parentRepository, IMapper mapper)
	{
		_parentRepository = parentRepository;
		_mapper = mapper;
	}

	public async Task<BaseResponse> Handle(GetParentRequest request, CancellationToken cancellationToken)
	{
		var parent = await _parentRepository.GetAsync(request.ParentId);
		BaseResponse response;
		if (parent == null)
		{
			response = new BaseResponse
			{
				StatusCode = 404,
				Success = false,
				Message = "Parent not found",
				Errors = new List<string>() { "Parent with id not found" }
			};
		}
        else
        {
			var parentDto = _mapper.Map<GetParentDto>(parent);
			response = new BaseResponse
			{
				StatusCode = 200,
				Success = true,
				Message = "Parent fetched successfully",
				Data = parentDto
			};
        }

		return response;
    }
}
