

namespace AcademyADO_NET_Homework;

class Group
{
    public int GroupId { get; set; }
    public string GroupName { get; set; }
    public int Rating { get; set; }
    public int Year { get; set; }
    public List<Student> Students { get; set; } = [];
    public List<Teacher> Teachers { get; set; } = [];
}
