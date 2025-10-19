namespace HospitalSystem.Entities
{
    public class Clinic
    {
        public int ClinicId { get; set; }

        public string Name { get; set; }

        public string Address { get; set; }

        public ICollection<Doctor> Doctors { get; set; }
        public ICollection<Employee> Employees { get; set; }
    }

}
