using backend.Application.Common.Interfaces;
using backend.Application.Feature.Roles.DTOs;
using backend.Shared.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.Application.Features.Roles.Queries
{
    public record GetRolesQuery : IRequest<Result<List<RoleDto>>>;

    public class GetRolesQueryHandler(
        IRoleRepository roleRepository)
        : IRequestHandler<GetRolesQuery, Result<List<RoleDto>>>
    {
        public async Task<Result<List<RoleDto>>> Handle(GetRolesQuery request, CancellationToken cancellationToken)
        {
            var roles = await roleRepository.GetAllAsync(cancellationToken);

            var roleDtos = new List<RoleDto>();
            foreach (var role in roles)
            {
                var userCount = await roleRepository.GetUserCountAsync(role.Id, cancellationToken);
                roleDtos.Add(new RoleDto(
                    role.Id,
                    role.Name!,
                    role.Description ?? "",
                    userCount,
                    new List<string>(),
                    role.IsSystem
                ));
            }

            return Result.Success(roleDtos);
        }
    }
}
