using System.Collections.Generic;
using Travel.Domain.Entities;

namespace Travel.Domain.Interfaces
{
    public interface IUserRepository
    {
        List<User> GetAllUser();
        User? GetUserById(int id);
        bool AddUser(User user);
        bool UpdateUser(User user);
        bool DeleteUserById(int id);
    }
}
