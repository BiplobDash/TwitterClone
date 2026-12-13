using TwitterClone.Application.Dtos;

namespace TwitterClone.Application.Interfaces
{
    public interface IRoleService
    {
        List<RoleDto> GetRoles();
    }
}
