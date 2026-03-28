using Travel.Application.Interfaces;
using Travel.Domain.Entities;
using Travel.Domain.Interfaces;

namespace Travel.Application.Services
{
    public class PackageService : IPackageService
    {
        private readonly IPackageRepository _repo;

        public PackageService(IPackageRepository repo)
        {
            _repo = repo;
        }

        public List<Package> GetAll() => _repo.GetAll();
        public Package? GetById(int id) => _repo.GetById(id);
        public int Create(Package package) => _repo.Create(package);
        public bool Update(Package package) => _repo.Update(package);
        public bool Delete(int id) => _repo.Delete(id);
    }
}
