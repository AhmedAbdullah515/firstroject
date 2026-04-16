using Microsoft.EntityFrameworkCore;

namespace Hotel_system.Models
{
    public class Appdbcontext:DbContext
    {
        public Appdbcontext(DbContextOptions<Appdbcontext> options):base(options) { }
                
        public DbSet<User> Users { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<ServiceType> ServiceTypes { get; set; }
        public DbSet<Bookingrecord> Bookingrecords { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Bookingrecord>().HasOne(a=>a.serviceType).WithMany(e=>e.bookingrecords).HasForeignKey(a=>a.ServiceTypeID).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Bookingrecord>().HasOne(a=>a.room).WithMany(e=>e.booksrecord).HasForeignKey(f=>f.RoomId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Bookingrecord>().HasOne(e => e.user).WithMany(f => f.bookingrecords).HasForeignKey(i => i.UserId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
