using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore; // إضافة هذا
using Darbelmarefa.Models;

namespace Darbelmarefa.Data
{
    public class ApplicationDbContext : IdentityDbContext // استبدال DbContext بـ IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Stage> Stages { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<Neighborhood> Neighborhoods { get; set; }
        public DbSet<Request> Requests { get; set; }
        public DbSet<Service> Services { get; set; } // إبقاء جدول الخدمات
    }
}