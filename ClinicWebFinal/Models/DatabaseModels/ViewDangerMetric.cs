using System;
using System.Collections.Generic;

namespace ClinicWebFinal.fModels;

public partial class ViewDangerMetric
{
    public string Фамилия { get; set; } = null!;

    public string Имя { get; set; } = null!;

    public string? Отчество { get; set; }

    public string ТипИзмерения { get; set; } = null!;

    public decimal? МинЗначние { get; set; }

    public decimal? МаксЗначение { get; set; }

    public decimal Значение { get; set; }

    public string ЕдИзмерения { get; set; } = null!;
}
