

namespace AcademyADO_NET_Homework;

class Department
{
    public int DepartmentId { get; set; }
    public decimal Financing { get; set; }
    public string DepartmentName { get; set; }
    public List<Teacher> Teacher { get; set; } = [];
}
