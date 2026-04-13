using System;
using System.Collections.Generic;

namespace TemperatureApi.Models;

public partial class Temperature
{
    public int Id { get; set; }

    public decimal? Value { get; set; }

    public string? IdSesion { get; set; }

    public DateTime? CreationDate { get; set; }
}
