

namespace AcademyADO_NET_Homework;

class Faculty
{
    public int FacultyId { get; set; }
    public string FacultyName { get; set; }
    public List<Student> Students { get; set; } = [];
}
