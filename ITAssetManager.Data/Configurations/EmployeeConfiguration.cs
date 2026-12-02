using ITAssetManager.DataModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ITAssetManager.Data.Configurations
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> entity)
        {
            // Hide soft-deleted employees from every normal query
            entity
                .HasQueryFilter(e => e.IsDeleted == false);

            // Two employees can't share the same work email
            entity
                .HasIndex(e => e.Email)
                .IsUnique();

            // Many employees -> one department.
            // A department that still has employees can't be deleted.
            entity
                .HasOne(e => e.Department)
                .WithMany(d => d.Employees)
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            // One employee <-> at most one login account (one-to-one).
            entity
                .HasOne(e => e.User)
                .WithOne()
                .HasForeignKey<Employee>(e => e.UserId)
                .OnDelete(DeleteBehavior.SetNull);


            entity.HasData(
                new Employee { Id = 1, FirstName = "Ivan", LastName = "Petrov", Email = "ivan.petrov@company.com", JobTitle = "System Administrator", DepartmentId = 1 },
                new Employee { Id = 2, FirstName = "Maria", LastName = "Georgieva", Email = "maria.georgieva@company.com", JobTitle = "Accountant", DepartmentId = 2 },
                new Employee { Id = 3, FirstName = "Georgi", LastName = "Dimitrov", Email = "georgi.dimitrov@company.com", JobTitle = "HR Specialist", DepartmentId = 3 },
                new Employee { Id = 4, FirstName = "Elena", LastName = "Ivanova", Email = "elena.ivanova@company.com", JobTitle = "Operations Coordinator", DepartmentId = 4 });
        }
    }
}
