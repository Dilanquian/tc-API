using API.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace API.Data{

    /// <summary>
    /// 
    /// </summary>
    /// <param name="options"></param>

    
    public class ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        :IdentityDbContext(options){

        public DbSet<Purchase>Purchase { get; set; }
        public DbSet<Photography> phograpy { get; set; }
        public DbSet<Category> Category { get; set; }
        public DbSet<Myuser>Myuser { get; set; }
      

    }
}
