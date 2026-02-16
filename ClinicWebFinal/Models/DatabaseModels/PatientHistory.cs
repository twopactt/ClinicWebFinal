using System;
using System.Collections.Generic;

namespace ClinicWebFinal.fModels;

public partial class PatientHistory
{
    public int Id { get; set; }

    public int PatientId { get; set; }

    public int DiagnosisId { get; set; }

    public int DiagnosisStatusId { get; set; }

    public DateOnly DiagnosisDate { get; set; }

    public string? Notes { get; set; }

    public virtual Diagnosis Diagnosis { get; set; } = null!;

    public virtual DiagnosisStatus DiagnosisStatus { get; set; } = null!;

    public virtual Patient Patient { get; set; } = null!;
}
