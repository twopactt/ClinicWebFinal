using System;
using System.Collections.Generic;

namespace ClinicWebFinal.fModels;

public partial class ViewMetric
{
    public string Фамилия { get; set; } = null!;

    public string Имя { get; set; } = null!;

    public string? Отчество { get; set; }

    public DateOnly ДеньРождения { get; set; }

    public int Рост { get; set; }

    public decimal Вес { get; set; }

    public string ГруппаКрови { get; set; } = null!;

    public string ТипИзмерения { get; set; } = null!;

    public decimal? МинЗначение { get; set; }

    public decimal? МаксЗначение { get; set; }

    public string ЕдИзмерения { get; set; } = null!;

    public decimal Значение { get; set; }

    public DateTime ДатаИзмерения { get; set; }
}
