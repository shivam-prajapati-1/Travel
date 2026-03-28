using Dapper;
using System.Collections.Generic;
using System.Linq;
using Travel.Domain.Entities;
using Travel.Domain.Interfaces;
using Travel.Infrastructure.Data;

namespace Travel.Infrastructure.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly ApplicationDbContext _db;
        public RoleRepository(ApplicationDbContext db) => _db = db;

        public List<Role> GetAllRoles()
        {
            const string sql = "SELECT Id, Name FROM Roles";
            using var conn = _db.CreateConnection();
            return conn.Query<Role>(sql).ToList();
        }

        public Role? GetRoleById(int id)
        {
            const string sql = "SELECT Id, Name FROM Roles WHERE Id=@Id";
            using var conn = _db.CreateConnection();
            return conn.QueryFirstOrDefault<Role>(sql, new { Id = id });
        }

        public Role? GetRoleByName(string name)
        {
            const string sql = "SELECT Id, Name FROM Roles WHERE Name=@Name";
            using var conn = _db.CreateConnection();
            return conn.QueryFirstOrDefault<Role>(sql, new { Name = name });
        }

        public int AddRole(Role role)
        {
            const string sql = "INSERT INTO Roles (Name) VALUES (@Name); SELECT CAST(SCOPE_IDENTITY() as int);";
            using var conn = _db.CreateConnection();
            return conn.QuerySingle<int>(sql, role);
        }

        public bool DeleteRole(int id)
        {
            const string sql = "DELETE FROM Roles WHERE Id=@Id";
            using var conn = _db.CreateConnection();
            return conn.Execute(sql, new { Id = id }) > 0;
        }

        // user-role
        public bool AddUserRole(int userId, int roleId)
        {
            const string sql = @"IF NOT EXISTS (SELECT 1 FROM UserRoles WHERE UserId=@UserId AND RoleId=@RoleId)
                                 INSERT INTO UserRoles (UserId, RoleId) VALUES(@UserId, @RoleId);";
            using var conn = _db.CreateConnection();
            return conn.Execute(sql, new { UserId = userId, RoleId = roleId }) > 0;
        }

        public bool RemoveUserRole(int userId, int roleId)
        {
            const string sql = "DELETE FROM UserRoles WHERE UserId=@UserId AND RoleId=@RoleId";
            using var conn = _db.CreateConnection();
            return conn.Execute(sql, new { UserId = userId, RoleId = roleId }) > 0;
        }

        public List<Role> GetRolesByUserId(int userId)
        {
            const string sql = @"SELECT r.Id, r.Name
                                 FROM Roles r
                                 INNER JOIN UserRoles ur ON ur.RoleId = r.Id
                                 WHERE ur.UserId=@UserId";
            using var conn = _db.CreateConnection();
            return conn.Query<Role>(sql, new { UserId = userId }).ToList();
        }
    }
}
