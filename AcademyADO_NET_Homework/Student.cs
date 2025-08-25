namespace AcademyADO_NET_Homework;

class Student
{
    public int StudentId { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public int FacultyId { get; set; }
    public Faculty Faculty { get; set; }
    public int GroupId { get; set; } 
    public virtual Group Group { get; set; }

    public override string ToString()
    {
        return $"{FirstName} - {LastName}"; 
    }
}
