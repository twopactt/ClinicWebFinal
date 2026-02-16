using System;
using System.Collections.Generic;

namespace ClinicWebFinal.fModels;

public partial class Symptom
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int SymptomCategoryId { get; set; }

    public virtual ICollection<PatientCompaint> PatientCompaints { get; set; } = new List<PatientCompaint>();

    public virtual SymptomCategory SymptomCategory { get; set; } = null!;
}
