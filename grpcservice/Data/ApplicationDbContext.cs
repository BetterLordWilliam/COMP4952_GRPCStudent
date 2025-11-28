using System;
using grpcservice.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace grpcservice.Data;

public class ApplicationDbContext : DbContext
{
    public DbSet<Student>? Students { get; set; }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<Student>().HasData(
            new
            {
                StudentId = 1,
                FirstName = "Jane",
                LastName = "Smith",
                School = "Medicine"
            }, new
            {
                StudentId = 2,
                FirstName = "John",
                LastName = "Fisher",
                School = "Engineering"
            }, new
            {
                StudentId = 3,
                FirstName = "Pamela",
                LastName = "Baker",
                School = "Food Science"
            }, new
            {
                StudentId = 4,
                FirstName = "Peter",
                LastName = "Taylor",
                School = "Mining"
            }
        );
    }
}
