namespace IMS.API.ViewModels
{
    public class DepartmentsVM
    {
        public IReadOnlyList<DepartmentVM> Departments { get; }
        public DepartmentsVM(IReadOnlyList<DepartmentVM> departments)
        {
            Departments = departments;
        }
    }
}
