using System.Collections.Generic;
using Travel.Domain.Entities;

namespace Travel.Domain.Interfaces
{
    public interface IRoleRepository
    {
        List<Role> GetAllRoles();
        Role? GetRoleById(int id);
        Role? GetRoleByName(string name);
        int AddRole(Role role);
        bool DeleteRole(int id);

        // user-role
        bool AddUserRole(int userId, int roleId);
        bool RemoveUserRole(int userId, int roleId);
        List<Role> GetRolesByUserId(int userId);
    }
}
