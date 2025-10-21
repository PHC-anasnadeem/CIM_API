using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class vw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNA
{
    public string? DataTitle { get; set; }

    public string? TeamNo { get; set; }

    public string TeamMem { get; set; } = null!;

    public int? TotalVisits { get; set; }

    public int? RegistrationNotRequired { get; set; }

    public int? FoundLigitimateLNA { get; set; }

    public int? OtherLNA { get; set; }
}
