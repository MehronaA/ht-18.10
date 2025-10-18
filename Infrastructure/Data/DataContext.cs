using System;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class DataContext : DbContext
{
    public DataContext(DbContextOptions<DataContext> options) : base(options) { }

    public DbSet<Table> Tables { get; set; }
    public DbSet<Reservation> Reservations { get; set; }
    public DbSet<Customer> Customers { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        //relations
        modelBuilder.Entity<Table>()
        .HasMany(t => t.Reservations)
        .WithOne(r => r.Tables)
        .HasForeignKey(r => r.TableId)
        .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Customer>()
        .HasMany(c => c.Reservations)
        .WithOne(r => r.Customers)
        .HasForeignKey(r => r.CustomerId)
        .OnDelete(DeleteBehavior.Cascade);


        //anotations

        modelBuilder.Entity<Table>()
        .Property(t => t.Id)
        .ValueGeneratedOnAdd();

        modelBuilder.Entity<Table>()
        .Property(t => t.Number)
        .IsRequired();

        modelBuilder.Entity<Table>()
        .Property(t => t.Seats)
        .IsRequired();

        modelBuilder.Entity<Customer>()
        .Property(c => c.Id)
        .ValueGeneratedOnAdd();

        modelBuilder.Entity<Customer>()
        .Property(c => c.FullName)
        .HasMaxLength(250)
        .IsRequired();

        modelBuilder.Entity<Customer>()
        .Property(c => c.Phone)
        .HasMaxLength(11)
        .IsRequired();

        modelBuilder.Entity<Reservation>()
        .Property(r => r.Id)
        .ValueGeneratedOnAdd();

        modelBuilder.Entity<Reservation>()
        .Property(r => r.TableId)
        .IsRequired();

        modelBuilder.Entity<Reservation>()
        .Property(r => r.CustomerId)
        .IsRequired();

        modelBuilder.Entity<Reservation>()
        .Property(r => r.ReservationDate)
        .IsRequired();

        modelBuilder.Entity<Reservation>()
        .Property(r => r.ReservationEnd)
        .IsRequired();

        



        


    }
    }
