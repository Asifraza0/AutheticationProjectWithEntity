using AutheticationProjectWithEntity.Models;
using Microsoft.EntityFrameworkCore;

namespace AutheticationProjectWithEntity.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options) { }

        // ✅ Correct: Table name will be "Authentications"
        public DbSet<Authentication> UserInfo { get; set; }


    }
}
