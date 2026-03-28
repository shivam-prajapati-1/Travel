using System.Collections.Generic;
using Travel.Application.Interfaces;
using Travel.Domain.Interfaces;
using Travel.Domain.Entities;

namespace Travel.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;

        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }

        public List<User> GetAllUser()
        {
            return _repo.GetAllUser();
        }

        public User? GetUserById(int id)
        {
            return _repo.GetUserById(id);
        }

        public bool AddUser(User user)
        {
            return _repo.AddUser(user);
        }

        public bool UpdateUser(User user)
        {
            return _repo.UpdateUser(user);
        }

        public bool DeleteUserById(int id)
        {
            return _repo.DeleteUserById(id);
        }
    }
}
