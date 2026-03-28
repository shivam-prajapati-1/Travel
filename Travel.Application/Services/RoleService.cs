using System.Collections.Generic;
using Travel.Application.Interfaces;
using Travel.Domain.Entities;
using Travel.Domain.Interfaces;

namespace Travel.Application.Services
{
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _repo;

        public RoleService(IRoleRepository repo)
        {
            _repo = repo;
        }

        public List<Role> GetAllRoles()
        {
            return _repo.GetAllRoles();
        }

        public Role? GetRoleById(int id)
        {
            return _repo.GetRoleById(id);
        }

        public Role? GetRoleByName(string name)
        {
            return _repo.GetRoleByName(name);
        }

        public int AddRole(Role role)
        {
            return _repo.AddRole(role);
        }

        public bool DeleteRole(int id)
        {
            return _repo.DeleteRole(id);
        }

        // ⭐ IMPORTANT METHOD — Role Assign FIXED
        public bool AssignRoleToUser(int userId, int roleId)
        {
            return _repo.AddUserRole(userId, roleId);
        }

        public bool RemoveRoleFromUser(int userId, int roleId)
        {
            return _repo.RemoveUserRole(userId, roleId);
        }

        public List<Role> GetUserRoles(int userId)
        {
            return _repo.GetRolesByUserId(userId);
        }
    }
}
