using Dapper;
using System.Collections.Generic;
using System.Linq;
using Travel.Domain.Entities;
using Travel.Domain.Interfaces;
using Travel.Infrastructure.Data;

namespace Travel.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _db;
        public UserRepository(ApplicationDbContext db) => _db = db;

        public List<User> GetAllUser()
        {
            const string sql = "SELECT Id, Name, Email, Password FROM Users";
            using var conn = _db.CreateConnection();
            return conn.Query<User>(sql).ToList();
        }

        public User? GetUserById(int id)
        {
            const string sql = "SELECT Id, Name, Email, Password FROM Users WHERE Id = @Id";
            using var conn = _db.CreateConnection();
            return conn.QueryFirstOrDefault<User>(sql, new { Id = id });
        }

        public bool AddUser(User user)
        {
            const string sql = @"INSERT INTO Users (Name, Email, Password)
                                 VALUES (@Name, @Email, @Password)";
            using var conn = _db.CreateConnection();
            return conn.Execute(sql, user) > 0;
        }

        public bool UpdateUser(User user)
        {
            const string sql = @"UPDATE Users SET Name=@Name, Email=@Email, Password=@Password WHERE Id=@Id";
            using var conn = _db.CreateConnection();
            return conn.Execute(sql, user) > 0;
        }

        public bool DeleteUserById(int id)
        {
            const string sql = "DELETE FROM Users WHERE Id = @Id";
            using var conn = _db.CreateConnection();
            return conn.Execute(sql, new { Id = id }) > 0;
        }
    }
}
