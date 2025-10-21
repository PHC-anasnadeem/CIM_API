using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class AQC_DASHBOARD_AGGREGATES_Staging
{
    public int PKID { get; set; }

    public string? MODULE { get; set; }

    public string? LEVEL { get; set; }

    public int seq_no { get; set; }

    public string? SECTION { get; set; }

    public string? TYPE { get; set; }

    public string? ATTRIBUTE_LEVEL_1 { get; set; }

    public string? ATTRIBUTE_LEVEL_2 { get; set; }

    public string? ATTRIBUTE_LEVEL_3 { get; set; }

    public double? NUMERIC_VALUE { get; set; }

    public string? DESCRIPTIVE_VALUE { get; set; }
}
