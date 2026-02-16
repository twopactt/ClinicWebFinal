using System;
using System.Collections.Generic;

namespace ClinicWebFinal.fModels;

public partial class PrescriptionArchive
{
    public int Id { get; set; }

    public int PatientId { get; set; }

    public int MedicationId { get; set; }

    public DateOnly UpdatedDate { get; set; }

    public virtual Medication Medication { get; set; } = null!;

    public virtual Patient Patient { get; set; } = null!;
}
