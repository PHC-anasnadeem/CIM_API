using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class vw_GetAllCaseLitigationDetail
{
    public int CaseLitigationID { get; set; }

    public int FileNo { get; set; }

    public string CaseNo { get; set; } = null!;

    [StringLength(50)]
    public string CourtName { get; set; } = null!;

    [StringLength(255)]
    public string? District { get; set; }

    [StringLength(500)]
    public string CouncilorName { get; set; } = null!;

    [StringLength(50)]
    public string TehsilDesc { get; set; } = null!;

    [StringLength(50)]
    public string? ReferenceNo { get; set; }

    public int DirectorateID { get; set; }

    public int CourtID { get; set; }

    public int CounselID { get; set; }

    [StringLength(50)]
    public string DirectorateName { get; set; } = null!;

    public int StageID { get; set; }

    [StringLength(150)]
    public string CaseStageDesc { get; set; } = null!;

    public int DistrictID { get; set; }

    public int TehsilID { get; set; }

    public bool? InterimRelief { get; set; }

    public string? CaseTitle { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CaseReceivedDate { get; set; }

    public string Remarks { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? InterimReleifDate { get; set; }
}
