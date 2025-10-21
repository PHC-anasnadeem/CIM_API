using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblHCEComplaintTransaction")]
public partial class tblHCEComplaintTransaction
{
    [Key]
    public int Transaction_ID { get; set; }

    public int HCEComplaint_ID { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? App_Status { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Transaction_Date { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? TransactionBy { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Comments { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ComplaintStatus_Admin { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ComplaintScope { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? isApplicable { get; set; }

    public bool? isDeleted { get; set; }
}
