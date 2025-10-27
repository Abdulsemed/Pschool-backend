using Application.Features.Parents.Request.Commands;
using Application.Persistence;
using AutoMapper;
using Domain.Models;
using Domain.Responses;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Parents.Handler.Commands;

public class CreateParentCommandHandler : IRequestHandler<CreateParentCommand, BaseResponse>
{
	private readonly IParentRepository _parentRepository;
	private readonly IMapper _mapper;
	public CreateParentCommandHandler(IParentRepository parentRepository, IMapper mapper)
	{
		_parentRepository = parentRepository;
		_mapper = mapper;
	}

	public async Task<BaseResponse> Handle(CreateParentCommand request, CancellationToken cancellationToken)
	{
		BaseResponse response;
		var parentDto = _mapper.Map<ParentModel>(request.CreateParent);
		await _parentRepository.Add(parentDto);

		response = new BaseResponse
		{
			Message = "Parent created successfully",
			StatusCode = 201,
			Success = true,
		};

		return response;
	}
}
