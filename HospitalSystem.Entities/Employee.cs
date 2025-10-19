namespace HospitalSystem.Entities
{
    public class Employee
    {
        public int EmployeeId { get; set; }

        public string Name { get; set; }

        public string Position { get; set; }

        public int ClinicId { get; set; }

        public Clinic Clinic { get; set; }
    }

}
