using Dapper;
using Travel.Domain.Entities;
using Travel.Domain.Interfaces;
using Travel.Infrastructure.Data;

namespace Travel.Infrastructure.Repositories
{
    public class PackageRepository : IPackageRepository
    {
        private readonly ApplicationDbContext _db;

        public PackageRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public List<Package> GetAll()
        {
            const string sql = "SELECT * FROM Packages ORDER BY CreatedAt DESC";
            using var conn = _db.CreateConnection();
            return conn.Query<Package>(sql).ToList();
        }

        public Package? GetById(int id)
        {
            const string sql = "SELECT * FROM Packages WHERE Id=@Id";
            using var conn = _db.CreateConnection();
            return conn.QueryFirstOrDefault<Package>(sql, new { Id = id });
        }

        public int Create(Package package)
        {
            const string sql = @"
                INSERT INTO Packages
                (Title, ImageUrl, Description, Rate, Duration, Highlights, DepartureDates, Inclusion, Exclusion, Itinerary)
                VALUES
                (@Title, @ImageUrl, @Description, @Rate, @Duration, @Highlights, @DepartureDates, @Inclusion, @Exclusion, @Itinerary);
                SELECT CAST(SCOPE_IDENTITY() as int);";

            using var conn = _db.CreateConnection();
            return conn.QuerySingle<int>(sql, package);
        }

        public bool Update(Package package)
        {
            const string sql = @"
                UPDATE Packages SET
                    Title=@Title,
                    ImageUrl=@ImageUrl,
                    Description=@Description,
                    Rate=@Rate,
                    Duration=@Duration,
                    Highlights=@Highlights,
                    DepartureDates=@DepartureDates,
                    Inclusion=@Inclusion,
                    Exclusion=@Exclusion,
                    Itinerary=@Itinerary
                WHERE Id=@Id";

            using var conn = _db.CreateConnection();
            return conn.Execute(sql, package) > 0;
        }

        public bool Delete(int id)
        {
            const string sql = "DELETE FROM Packages WHERE Id=@Id";
            using var conn = _db.CreateConnection();
            return conn.Execute(sql, new { Id = id }) > 0;
        }
    }
}
