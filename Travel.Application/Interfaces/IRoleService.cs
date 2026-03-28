using System.Collections.Generic;
using Travel.Domain.Entities;

namespace Travel.Application.Interfaces
{
    public interface IRoleService
    {
        List<Role> GetAllRoles();
        Role? GetRoleById(int id);
        Role? GetRoleByName(string name);
        int AddRole(Role role);
        bool DeleteRole(int id);

        bool AssignRoleToUser(int userId, int roleId);
        bool RemoveRoleFromUser(int userId, int roleId);
        List<Role> GetUserRoles(int userId);
    }
}
