using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class vw_GetAggregatedPlan_TeamWiseCounts
{
    public int? seqno { get; set; }

    public string? datatitle { get; set; }

    public string? teamno { get; set; }

    public string teammem { get; set; } = null!;

    public string TeamMemID { get; set; } = null!;

    public int? TotalVisits { get; set; }

    public int? FunctionalSealedTotal { get; set; }

    public int? ClosedSealedTotal { get; set; }

    public int? AlreadySealedByDistrictGovt { get; set; }

    public int? TotalSealed { get; set; }

    public int? FoundLegitimate { get; set; }

    public int? NotFound { get; set; }

    public int? ShiftedToAnotherPlace { get; set; }

    public int? ShutDown { get; set; }

    public int? ConvertedToOtherBusiness { get; set; }

    public int? MarkForSurvillance { get; set; }

    public int? NotSealedTotal { get; set; }

    public int? TotalFIR { get; set; }

    public int? TotalImages { get; set; }

    public int? CloseSealedInspection { get; set; }

    public int? LNATotal { get; set; }

    public int? VisitOnComplaintTotal { get; set; }

    public int? SealTemperedTotal { get; set; }

    public int? NonRegisterHCENoticeIssuedTotal { get; set; }
}
