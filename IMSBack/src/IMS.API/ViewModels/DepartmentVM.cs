namespace IMS.API.ViewModels
{
    public class DepartmentVM : ViewModelBase
    {
        public Guid Id { get; }
        public string TechnicalName { get; }
        public string DisplayName { get; }

        public DepartmentVM( Guid id, string technicalName, string displayName)
        {
            Id = id;
            TechnicalName = technicalName;
            DisplayName = displayName;
        }
    }
}
