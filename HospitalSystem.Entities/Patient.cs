namespace HospitalSystem.Entities
{
    public class Patient
    {
        public int PatientId { get; set; }

        public string Name { get; set; }

        public int Age { get; set; }

        public string PhoneNumber { get; set; }

        public ICollection<Reservation> Reservations { get; set; }
    }

}
