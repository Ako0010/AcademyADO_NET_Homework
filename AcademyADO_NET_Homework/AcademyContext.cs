

using Microsoft.EntityFrameworkCore;

namespace AcademyADO_NET_Homework;

class AcademyContext : DbContext
{
   public AcademyContext()
    {
        Database.EnsureDeleted();
        Database.EnsureCreated();
    }

    public DbSet<Group> Group { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<Faculty> Faculties { get; set; }
    public DbSet<Teacher> Teachers { get; set; }
    public DbSet<Student> Students { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=Academyy;Integrated Security=True;Trust Server Certificate=True;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
        .Entity<Group>()
        .Property(x => x.GroupName)
        .IsRequired()
        .HasMaxLength(10);

        modelBuilder
            .Entity<Group>()
            .HasIndex(x => x.GroupName)
            .IsUnique();

        modelBuilder
            .Entity<Group>()
            .Property(x => x.GroupId)
            .HasColumnName("Id")
            .ValueGeneratedOnAdd();

        modelBuilder
            .Entity<Group>()
            .ToTable(x => x.HasCheckConstraint("CK_Year",
            "Year >= 1 AND Year <= 5"));

        modelBuilder
            .Entity<Group>()
            .ToTable(x => x.HasCheckConstraint("CK_Rating",
            "Rating >= 0 AND Rating <= 5"));

        modelBuilder
            .Entity<Department> ()
            .Property(x => x.DepartmentId)
            .HasColumnName("Id")
            .ValueGeneratedOnAdd();

        modelBuilder
            .Entity<Department>()
            .Property(x => x.DepartmentName)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder
            .Entity<Department>()
            .Property(x => x.Financing)
            .IsRequired()
            .HasDefaultValue(0)
            .HasColumnType("money");

        modelBuilder 
            .Entity<Department>()
            .ToTable(x => x.HasCheckConstraint("CK_DepartmentFinancing",
            "Financing >= 0"));

        modelBuilder
            .Entity<Department>()
            .HasIndex(x => x.DepartmentName)
            .IsUnique();

        modelBuilder
            .Entity<Faculty>()
            .Property(x => x.FacultyId)
            .HasColumnName("Id")
            .ValueGeneratedOnAdd();

        modelBuilder
            .Entity<Faculty>()
            .Property(x => x.FacultyName)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder
            .Entity<Faculty>()
            .HasIndex(x => x.FacultyName)
            .IsUnique();

        modelBuilder
            .Entity<Teacher>()
            .Property(x => x.TeacherId)
            .HasColumnName("Id")
            .ValueGeneratedOnAdd();

        modelBuilder
            .Entity<Teacher>()
            .Property(x => x.FirstName)
            .IsRequired();

        modelBuilder
            .Entity<Teacher>()
            .Property(x => x.LastName)
            .IsRequired();

        modelBuilder
            .Entity<Teacher>()
            .Property(x => x.Salary)
            .IsRequired()
            .HasDefaultValue(0)
            .HasColumnType("money");

        modelBuilder
            .Entity<Teacher>()
            .ToTable(x => x.HasCheckConstraint("CK_TeacherSalary",
            "Salary > 0"));

        modelBuilder
            .Entity<Teacher>()
            .Property(x => x.Premium)
            .IsRequired()
            .HasDefaultValue(0)
            .HasColumnType("money");

        modelBuilder
            .Entity<Teacher>()
            .ToTable(x => x.HasCheckConstraint("CK_TeacherPremium",
            "Premium >= 0"));

        modelBuilder
            .Entity<Teacher>()
            .Property(x => x.EmploymentDate)
            .IsRequired()
            .HasColumnType("date");

        modelBuilder
            .Entity<Teacher>()
            .ToTable(x => x.HasCheckConstraint("CK_TeacherEmploymentDate",
            "EmploymentDate >= '1990-01-01' "));

        modelBuilder.Entity<Teacher>()
            .HasOne(t => t.Department)
            .WithMany(d => d.Teacher)
            .HasForeignKey(t => t.DepartmentId);

        modelBuilder.Entity<Student>()
            .HasOne(s => s.Faculty)
            .WithMany(f => f.Students)
            .HasForeignKey(s => s.FacultyId);

        modelBuilder.Entity<Student>()
            .HasOne(s => s.Group)
            .WithMany(g => g.Students)
            .HasForeignKey(s => s.GroupId);

        modelBuilder.Entity<Teacher>()
            .HasMany(t => t.Groups)
            .WithMany(g => g.Teachers);
 

    modelBuilder
            .Entity<Student>()
            .Property(x => x.StudentId)
            .HasColumnName("Id")
            .ValueGeneratedOnAdd();

        modelBuilder
           .Entity<Student>()
           .Property(x => x.FirstName)
           .IsRequired();

        modelBuilder
           .Entity<Student>()
           .Property(x => x.LastName)
           .IsRequired();

        modelBuilder
           .Entity<Student>()
           .Property(x => x.GroupId)
           .IsRequired()
           .HasColumnName("Id_Group");
    }

}
