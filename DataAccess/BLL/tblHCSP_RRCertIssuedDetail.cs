using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblHCSP_RRCertIssuedDetail
{
    [Key]
    public int RRCertIssued_ID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? rrCertIssueDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? rrCertExpiryDate { get; set; }

    [StringLength(50)]
    public string? rrCertNo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    public int? hcp_recID { get; set; }
}
