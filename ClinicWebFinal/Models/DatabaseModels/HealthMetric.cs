using System;
using System.Collections.Generic;

namespace ClinicWebFinal.fModels;

public partial class HealthMetric
{
    public int Id { get; set; }

    public int PatientId { get; set; }

    public int MetricTypeId { get; set; }

    public decimal Value { get; set; }

    public DateTime MeasuredDate { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual MetricType MetricType { get; set; } = null!;

    public virtual Patient Patient { get; set; } = null!;
}
