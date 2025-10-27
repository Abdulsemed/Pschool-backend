using Application.Features.Parents.Request.Commands;
using Application.Persistence;
using AutoMapper;
using Domain.Responses;
using MediatR;

namespace Application.Features.Parents.Handler.Commands;
public class UpdateParentCommandHandler : IRequestHandler<UpdateParentCommand, BaseResponse>
{
	private readonly IParentRepository _parentRepository;
	private readonly IMapper _mapper;
	public UpdateParentCommandHandler(IParentRepository parentRepository, IMapper mapper)
	{
		_parentRepository = parentRepository;
		_mapper = mapper;
	}
	public async Task<BaseResponse> Handle(UpdateParentCommand request, CancellationToken cancellationToken)
	{
		BaseResponse response;
		var parent = await _parentRepository.GetAsync(request.ParentID);
		if (parent == null)
		{
			response = new BaseResponse
			{
				StatusCode = 404,
				Success = false,
				Message = "Parent not found",
				Errors = new List<string>() { "Parent id not found" }
			};
		}
		else
		{

			_mapper.Map(request.UpdateParent, parent);
			await _parentRepository.Update(parent);

			response = new BaseResponse
			{
				Message = "Parent updated successfully",
				StatusCode = 200,
				Success = true,
				Data = parent
			};
		}

		return response;
	}
}
