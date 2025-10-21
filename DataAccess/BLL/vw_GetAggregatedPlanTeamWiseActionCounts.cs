using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class vw_GetAggregatedPlanTeamWiseActionCounts
{
    public int PlanID { get; set; }

    public string? DataTitle { get; set; }

    public string? TeamNo { get; set; }

    public string TeamMem { get; set; } = null!;

    [StringLength(255)]
    public string? District { get; set; }

    public int? TotalVisits { get; set; }

    public int? FunctionalSealedTotal { get; set; }

    public int? ClosedSealedTotal { get; set; }

    public int? AlreadySealedByDistrictGovt { get; set; }

    public int? TotalSealed { get; set; }

    public int? AQCFoundLegitimate { get; set; }

    public int? NotFound { get; set; }

    public int? ShiftedToAnotherPlace { get; set; }

    public int? ShutDown { get; set; }

    public int? ConvertedToOtherBusiness { get; set; }

    public int? MarkForSurvillance { get; set; }

    public int? NotSealedTotal { get; set; }

    public int? TotalFIR { get; set; }

    public int? TotalImages { get; set; }

    public int? CloseSealedInspection { get; set; }

    public int? RegistrationNotRequired { get; set; }

    public int? LicFoundLigitimate { get; set; }

    public int? Others { get; set; }
}
