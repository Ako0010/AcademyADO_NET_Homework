using AcademyADO_NET_Homework;

using AcademyContext db = new();

Faculty faculty1 = new()
{
    FacultyName = "Full Stack Developer"
};

Faculty faculty2 = new()
{
    FacultyName = "Cyber Security"
};

db.Faculties.AddRange(faculty1, faculty2);

Group group1 = new()
{
    GroupName = "FSDM_Oct24",
    Rating = 5,
    Year = 2
};

Group group2 = new()
{
    GroupName = "CYBR_Oct24",
    Rating = 4,
    Year = 2
};

db.Group.AddRange(group1, group2);

Department dep1 = new()
{
    DepartmentName = "Full Stack Developer Teacher",
    Financing = 50000
};

Department dep2 = new()
{
    DepartmentName = "Cyber Security Teacher",
    Financing = 30000
};

db.Departments.AddRange(dep1, dep2);

Teacher teacher1 = new()
{
    FirstName = "Nadir",
    LastName = "Zamanov",
    Salary = 1500,
    Premium = 200,
    EmploymentDate = new DateTime(1990, 1, 5),
    Department = dep1
};
Teacher teacher2 = new()
{
    FirstName = "Aysel",
    LastName = "Quliyeva",
    Salary = 1800,
    Premium = 250,
    EmploymentDate = new DateTime(2005, 3, 20),
    Department = dep2
};
db.Teachers.AddRange(teacher1, teacher2);

Student student1 = new()
{
    FirstName = "Akif",
    LastName = "Ismayilov",
    Faculty = faculty1,
    Group = group1
};
Student student2 = new()
{
    FirstName = "Nigar",
    LastName = "Malikova",
    Faculty = faculty2,
    Group = group2
};
db.Students.AddRange(student1, student2);

teacher1.Groups.Add(group1);
teacher2.Groups.Add(group2);

db.SaveChanges();


