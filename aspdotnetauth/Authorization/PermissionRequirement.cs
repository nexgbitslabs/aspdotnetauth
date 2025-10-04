using Microsoft.AspNetCore.Authorization;

namespace aspdotnetauth.Authorization
{
    public class PermissionRequirement : IAuthorizationRequirement
    {
        public string TableName { get; }
        public string Action { get; }

        public PermissionRequirement(string tableName, string action)
        {
            TableName = tableName;
            Action = action;
        }
    }
}
