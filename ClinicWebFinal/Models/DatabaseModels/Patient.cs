using System;
using System.Collections.Generic;

namespace ClinicWebFinal.fModels;

public partial class Patient
{
    public int Id { get; set; }

    public string Surname { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Patronymic { get; set; }

    public int GenderId { get; set; }

    public int AddressId { get; set; }

    public string Email { get; set; } = null!;

    public DateOnly Birthday { get; set; }

    public string Phone { get; set; } = null!;

    public string Password { get; set; } = null!;

    public virtual Address Address { get; set; } = null!;

    public virtual ICollection<Consultaion> Consultaions { get; set; } = new List<Consultaion>();

    public virtual Gender Gender { get; set; } = null!;

    public virtual ICollection<HealthMetric> HealthMetrics { get; set; } = new List<HealthMetric>();

    public virtual ICollection<MedicalCard> MedicalCards { get; set; } = new List<MedicalCard>();

    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    public virtual ICollection<PatientCompaint> PatientCompaints { get; set; } = new List<PatientCompaint>();

    public virtual ICollection<PatientHistory> PatientHistories { get; set; } = new List<PatientHistory>();

    public virtual ICollection<PrescriptionArchive> PrescriptionArchives { get; set; } = new List<PrescriptionArchive>();

    public virtual ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();

    public virtual ICollection<WellnessJournal> WellnessJournals { get; set; } = new List<WellnessJournal>();
}
