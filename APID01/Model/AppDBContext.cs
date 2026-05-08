using APID01.Configurations;
using APID01.DTOS.Account;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace APID01.Model
{
    public class AppDBContext:IdentityDbContext<ApplicationUser>
    {
        public AppDBContext(DbContextOptions  dbContextoptions):base(dbContextoptions) { }
    
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //ApplyConfiguration 
            modelBuilder.ApplyConfiguration(new StudentConfigurations());
            modelBuilder.ApplyConfiguration(new DepartmentConfigurations());
            base.OnModelCreating(modelBuilder);
        }

        #region DB
        public DbSet<Department> Departments { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }


        #endregion
    }
}
