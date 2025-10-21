using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
[Table("tblFollowUp")]
public partial class tblFollowUp
{
    public int recID { get; set; }

    public int? complaint_recID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? DecisionDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? CommunicationDate { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Compliance_Sought_from { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Decision { get; set; }

    [Unicode(false)]
    public string? ComplianceStatus { get; set; }

    [StringLength(150)]
    public string? insertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? insertedDate { get; set; }

    [StringLength(150)]
    public string? editedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }

    public bool? isDeleted { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PHCComplaintNo { get; set; }
}
