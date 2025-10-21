using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblHcsp_PreAssessment_Transaction
{
    [Key]
    public long PreAssesmentTransID { get; set; }

    public long PreAssesmentID { get; set; }

    public int Hcp_recID { get; set; }

    [StringLength(50)]
    public string PhcRegistrationNo { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? PreAssesmentDate { get; set; }

    [Unicode(false)]
    public string? PreAssesmentTeam { get; set; }

    public int? PreAssesmentScore { get; set; }

    public bool? isQualified { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertDate { get; set; }

    public int? flag { get; set; }

    public string? reportPath { get; set; }
}
