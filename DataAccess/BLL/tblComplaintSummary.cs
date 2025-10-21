using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblComplaintSummary")]
public partial class tblComplaintSummary
{
    [Key]
    public int ID { get; set; }

    public int? TotalRec { get; set; }

    public int? InProcess { get; set; }

    public int? InLimini { get; set; }

    public int? Decided { get; set; }

    public int? ReadyForDisposalByCompitantAuthority { get; set; }

    public int? CaseReportSubmitted { get; set; }

    public int? MatterinCourt { get; set; }
}
