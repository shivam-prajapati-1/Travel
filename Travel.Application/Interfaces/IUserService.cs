using System.Collections.Generic;
using Travel.Domain.Entities;

namespace Travel.Application.Interfaces
{
    public interface IUserService
    {
        List<User> GetAllUser();
        User? GetUserById(int id);
        bool AddUser(User user);
        bool UpdateUser(User user);
        bool DeleteUserById(int id);
    }
}
