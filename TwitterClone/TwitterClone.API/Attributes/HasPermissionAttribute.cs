using Microsoft.AspNetCore.Authorization;

namespace TwitterClone.API.Attributes
{
    public class HasPermissionAttribute : AuthorizeAttribute
    {
        public HasPermissionAttribute(string permission)
        {
            Policy = permission; 
        }
    }
}
