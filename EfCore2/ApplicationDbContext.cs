
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace EfCore2
{
    internal class ApplicationDbContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
        "Server=DESKTOP-PS1NMJJ\\SQLEXPRESS;Database=EfCore2;Trusted_Connection=True;TrustServerCertificate=True");

        }

        #region DbSet
        public DbSet<Organizer> Organizers { get; set; }
        public DbSet<OrganizerProfile> OrganizerProfiles { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Attendee> Attendees { get; set; }
        public DbSet<Registration> Registrations { get; set; }
        public DbSet<Badge> Badges { get; set; }

        public DbSet<OrganizerEvents> OrganizerEvents { get; set; }
        #endregion
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            #region FluentAPIs

            modelBuilder.Entity<Organizer>(entity =>
            {
                
                entity.HasOne(o => o.Profile)
                      .WithOne(p => p.Organizer)
                      .HasForeignKey<OrganizerProfile>(p => p.OrganizerId)
                      .IsRequired();


                entity.Property(o => o.Name)
                      .IsRequired()
                      .HasMaxLength(100);
  
            });

            modelBuilder.Entity<Attendee>(entity =>
            {
                entity.HasOne(a => a.Badge)
                      .WithOne(b => b.Attendee)
                      .HasForeignKey<Badge>(b => b.AttendeeId);

                entity.Property(a => a.FullName)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(a => a.Email)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.OwnsOne(a => a.Address); 
            });

            modelBuilder.Entity<Badge>(entity =>
            {
               

                entity.Property(b => b.BadgeNumber)
                .HasMaxLength(100);

               
            });

            modelBuilder.Entity<Registration>(entity =>
            {


                entity.Property(b => b.Note)
                .HasMaxLength(100);


            });

            

            
            #endregion
        }


    }
}
