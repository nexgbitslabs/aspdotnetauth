using Microsoft.AspNetCore.Authorization;

namespace aspdotnetauth.Authorization
{
    // This is used on controllers or actions
    public class PermissionAttribute : AuthorizeAttribute
    {
        public PermissionAttribute(string table, string action)
        {
            Policy = $"{table}:{action}"; // Policy string format "Table:Action"
        }
    }
}
