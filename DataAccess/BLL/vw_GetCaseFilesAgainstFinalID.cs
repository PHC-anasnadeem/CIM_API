using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class vw_GetCaseFilesAgainstFinalID
{
    public int? FinalID { get; set; }

    public int recID { get; set; }

    [StringLength(150)]
    public string? phcQuackSealedNo { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? quackPracticingField { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? editedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? SealedDate { get; set; }

    [StringLength(320)]
    public string? IsCourtCase { get; set; }

    [StringLength(59)]
    [Unicode(false)]
    public string? Status { get; set; }

    [StringLength(4000)]
    public string? FineImposed { get; set; }

    public string? HearingConducted { get; set; }

    public string? DeSealRequest { get; set; }

    public string? SummonIssue { get; set; }
}
