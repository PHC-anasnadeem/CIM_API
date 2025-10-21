using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class AQC_AGGREGATED_FACTS_Staging
{
    public int? Type { get; set; }

    public string? Division { get; set; }

    public string? District { get; set; }

    public string? Tehsil { get; set; }

    public string? Town { get; set; }

    public string? Category { get; set; }

    public string? Total_Quacks { get; set; }

    public double? Quack_Percentage_initial { get; set; }

    public double? Quack_Percentage_remaining { get; set; }

    public string? Visited { get; set; }

    public string? Remaining { get; set; }

    public int? visited_percentage { get; set; }

    public int? remaining_percentage { get; set; }

    public string? visited_with_percentage { get; set; }

    public string? remaining_with_percentage { get; set; }

    public string? Total_Teams_Visits { get; set; }

    public string? New_quacks { get; set; }
}
