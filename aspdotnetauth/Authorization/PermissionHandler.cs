using aspdotnetauth.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using System.Threading.Tasks;

namespace aspdotnetauth.Authorization
{
    public class PermissionHandler : AuthorizationHandler<PermissionRequirement>
    {
        private readonly IPermissionService _permissionService;

        public PermissionHandler(IPermissionService permissionService)
        {
            _permissionService = permissionService;
        }

        protected override async Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            PermissionRequirement requirement
            
            )
        {
            var role = context.User.FindFirstValue(ClaimTypes.Role);
            if (role == null)
                return;

            var hasPermission = await _permissionService.HasPermissionAsync(
                role,
                requirement.TableName,
                requirement.Action
            );

            if (hasPermission)
            {
                context.Succeed(requirement);
            }
        }
    }
}
