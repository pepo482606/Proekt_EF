using Microsoft.EntityFrameworkCore;
using HotelApp.Data.Models;
using System;
using System.Collections.Generic;

namespace HotelApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext()
        {
        }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Hotel> Hotels { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Guest> Guests { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            if (!options.IsConfigured)
            {
                options.UseMySql(
                    "server=127.0.0.1;port=330;database=reservations;user=hoteluser;password=hotelpass;",
                    new MySqlServerVersion(new Version(8, 0, 33))
                );
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Guest>()
                .HasOne(g => g.User)
                .WithMany(u => u.Guests)
                .HasForeignKey(g => g.user_id);

            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.User)
                .WithMany(u => u.Reservations)
                .HasForeignKey(r => r.user_id);

            modelBuilder.Entity<Room>()
                .HasOne(r => r.Hotel)
                .WithMany(h => h.Rooms)
                .HasForeignKey(r => r.hotel_id);

            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.Guest)
                .WithMany(g => g.Reservations)
                .HasForeignKey(r => r.guest_id);

            modelBuilder.Entity<Reservation>()
                .HasMany(r => r.Rooms)
                .WithMany(rm => rm.Reservations)
                .UsingEntity<Dictionary<string, object>>(
                    "reservation_rooms",
                    j => j
                        .HasOne<Room>()
                        .WithMany()
                        .HasForeignKey("room_id")
                        .OnDelete(DeleteBehavior.Cascade),
                    j => j
                        .HasOne<Reservation>()
                        .WithMany()
                        .HasForeignKey("reservation_id")
                        .OnDelete(DeleteBehavior.Cascade),
                    j =>
                    {
                        j.HasKey("reservation_id", "room_id");
                        j.ToTable("reservation_rooms");
                    }
                );
        }
    }
}
