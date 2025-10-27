using Application.Features.Parents.Request.Commands;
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

namespace Application.Features.Parents.Handler.Commands;
public class DeleteParentCommandHandler : IRequestHandler<DeleteParentCommand, BaseResponse>
{
	private readonly IParentRepository _parentRepository;
	private readonly IMapper _mapper;
	public DeleteParentCommandHandler(IParentRepository parentRepository, IMapper mapper)
	{
		_parentRepository = parentRepository;
		_mapper = mapper;
	}

	public async Task<BaseResponse> Handle(DeleteParentCommand request, CancellationToken cancellationToken)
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
			await _parentRepository.Delete(parent);
			response = new BaseResponse
			{
				StatusCode = 200,
				Success = true,
				Message = "Parent deleted successfully"
			};
		}

		return response;
	}
}
