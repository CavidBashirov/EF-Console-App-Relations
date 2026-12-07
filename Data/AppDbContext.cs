using Microsoft.EntityFrameworkCore;
using ORMApp.Models;


namespace ORMApp.Data
{
    internal class AppDbContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<StudentInfo> StudentInfos { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<BookAuthor> BookAuthors { get; set; }
        
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=DESKTOP-MHBVU3E\\SQLEXPRESS;Database=PA103AppDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
