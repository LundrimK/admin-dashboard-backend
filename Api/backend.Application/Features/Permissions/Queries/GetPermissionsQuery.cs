using backend.Application.Common.Interfaces;
using backend.Application.Feature.Permissions.DTOs;
using backend.Shared.Results;
using MediatR;

namespace backend.Application.Features.Permissions.Queries;

public record GetPermissionsQuery : IRequest<Result<List<PermissionDto>>>;

public class GetPermissionsQueryHandler(IPermissionRepository permissionRepository)
    : IRequestHandler<GetPermissionsQuery, Result<List<PermissionDto>>>
{
    public async Task<Result<List<PermissionDto>>> Handle(GetPermissionsQuery request, CancellationToken cancellationToken)
    {
        var permissions = await permissionRepository.GetAllAsync(cancellationToken);

        var permissionDtos = permissions.Select(p => new PermissionDto(
            p.Id,
            p.Name,
            p.Key,
            p.Group,
            p.Description ?? ""
        )).ToList();

        return Result.Success(permissionDtos);
    }
}