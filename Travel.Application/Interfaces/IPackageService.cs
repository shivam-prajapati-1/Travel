using System.Collections.Generic;
using Travel.Domain.Entities;

namespace Travel.Application.Interfaces
{
    public interface IPackageService
    {
        List<Package> GetAll();
        Package? GetById(int id);
        int Create(Package package);
        bool Update(Package package);
        bool Delete(int id);
    }
}
