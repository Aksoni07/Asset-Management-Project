using AssetManagement.Core.Entities; // import the shape of our Entities to Map them into Db schema
using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore; //import lib to support classes: DbContext, DbSet, and ModelBuilder
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace AssetManagement.DataAccess
{
    public class ApplicationDbContext : DbContext, IDataProtectionKeyContext // Inheriting the build in functionalities of DbContext class in our own class
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        // Contructor: Read '''Connection string''' from "appsetting.json" when system starts : packages it into an options object --> pass to DbContext.
        // Ensure how to connect with DB


        // Mapping of Core Entities with Db Tables:  TablesDbSet<Employee> maps to the Employees table.
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Asset> Assets { get; set; }
        public DbSet<AssetAssignmentHistory> AssetAssignmentHistories { get; set; }

        // Backs ASP.NET Core's Data Protection key ring with the database instead of the
        // container's local disk - the container filesystem is wiped on every restart/redeploy
        // (Render's free tier spins the container down after 15 min idle), which would otherwise
        // make every previously-issued login session unreadable and force a re-login.
        public DbSet<Microsoft.AspNetCore.DataProtection.EntityFrameworkCore.DataProtectionKey> DataProtectionKeys { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder) //InBuild Method: OnModelCreating Overrided: define database rules
        {
            base.OnModelCreating(modelBuilder); 
            //default Implementation: Set Relationship , check valdiation (Required), Set PK ,config Column name + Datatype

            // Configure unique constraint for SerialNumber on Asset
            modelBuilder.Entity<Asset>()
                .HasIndex(a => a.SerialNumber)
                .IsUnique();

            // SQL Server's datetime2 (used before the switch to PostgreSQL) carries no timezone
            // concept. Map DateTime columns the same way here ("timestamp without time zone").
            // Npgsql is strict about DateTime.Kind matching the column type (requires exactly
            // Unspecified for this column type), so every DateTime is normalized to Unspecified
            // on the way in/out regardless of whether the C# side used .Now, .UtcNow, or a
            // Blazor-bound value - this closes the whole class of Kind-mismatch errors for good.
            var dateTimeConverter = new ValueConverter<DateTime, DateTime>(
                v => DateTime.SpecifyKind(v, DateTimeKind.Unspecified),
                v => DateTime.SpecifyKind(v, DateTimeKind.Unspecified));
            var nullableDateTimeConverter = new ValueConverter<DateTime?, DateTime?>(
                v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Unspecified) : v,
                v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Unspecified) : v);

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties())
                {
                    if (property.ClrType == typeof(DateTime))
                    {
                        property.SetColumnType("timestamp without time zone");
                        property.SetValueConverter(dateTimeConverter);
                    }
                    else if (property.ClrType == typeof(DateTime?))
                    {
                        property.SetColumnType("timestamp without time zone");
                        property.SetValueConverter(nullableDateTimeConverter);
                    }
                }
            }
        }
    }
}

/*
Connect application to database 
Translate :  C# objects:Employee ---> database table rows.
Manage Conversation/Changes With DB
Save Changes into DB
*/

