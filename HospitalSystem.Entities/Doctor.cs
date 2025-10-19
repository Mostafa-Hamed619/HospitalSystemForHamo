namespace HospitalSystem.Entities
{
    public class Doctor
    {
        public int DoctorId { get; set; }

        public string Name { get; set; }

        public string Specialty { get; set; }

        public int ClinicId { get; set; }

        public Clinic Clinic { get; set; }
        public ICollection<Reservation> Reservations { get; set; }
    }

}
