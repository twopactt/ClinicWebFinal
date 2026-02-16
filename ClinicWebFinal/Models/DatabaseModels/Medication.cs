using System;
using System.Collections.Generic;

namespace ClinicWebFinal.fModels;

public partial class Medication
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<PrescriptionArchive> PrescriptionArchives { get; set; } = new List<PrescriptionArchive>();

    public virtual ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
}
