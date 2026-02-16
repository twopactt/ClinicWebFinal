using System;
using System.Collections.Generic;

namespace ClinicWebFinal.fModels;

public partial class Severity
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<PatientCompaint> PatientCompaints { get; set; } = new List<PatientCompaint>();
}
