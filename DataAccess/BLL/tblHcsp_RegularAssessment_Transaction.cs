using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblHcsp_RegularAssessment_Transaction
{
    [Key]
    public long RegularAssesmentTransID { get; set; }

    public long RegularAssesmentID { get; set; }

    public int Hcp_recID { get; set; }

    [StringLength(50)]
    public string PhcRegistrationNo { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? RegularAssesmentDate { get; set; }

    [Unicode(false)]
    public string? RegularAssesmentTeam { get; set; }

    public int? RegularAssesmentScore { get; set; }

    public bool? isQualified { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertDate { get; set; }
}
