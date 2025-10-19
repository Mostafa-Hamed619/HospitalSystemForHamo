namespace HospitalSystem.Entities
{
    public class Reservation
    {
        public int ReservationId { get; set; }

        public DateTime ReservationDate { get; set; }

        public string Notes { get; set; }

        public int DoctorId { get; set; }

        public int PatientId { get; set; }

        public Doctor Doctor { get; set; }
        public Patient Patient { get; set; }
    }

}
