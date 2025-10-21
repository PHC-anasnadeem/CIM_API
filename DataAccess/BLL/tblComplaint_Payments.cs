using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblComplaint_Payments
{
    [Key]
    public int recID { get; set; }

    public int? complaint_recID { get; set; }

    public int? isHCE { get; set; }

    [StringLength(100)]
    public string? paymentMethod { get; set; }

    [StringLength(100)]
    public string? instrumentNum { get; set; }

    public double? instrumentAmount { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? instrumentDate { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? bankName { get; set; }

    [StringLength(250)]
    public string? bankBranch { get; set; }

    public double? paymentRequired { get; set; }

    public bool? isERPintegrated { get; set; }

    [StringLength(150)]
    public string? invoiceNum { get; set; }

    [StringLength(50)]
    public string? invoiceStatus { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? insertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? insertedDate { get; set; }

    public double? exceed_shortageAmount { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplaintType { get; set; }

    public int? Complaint_multipleHCE_recID { get; set; }

    [StringLength(2000)]
    [Unicode(false)]
    public string? Comments { get; set; }

    public bool? isVerified { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Reason { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? editedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }
}
