using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblLicensePayment
{
    [Key]
    public int recID { get; set; }

    public int hcsp_recID { get; set; }

    public int licenxeFee_recID { get; set; }

    [StringLength(100)]
    public string? hceType { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? licenseType { get; set; }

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

    [StringLength(2000)]
    public string? Comments { get; set; }

    public bool? isVerified { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? editedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }

    public int? BedStrength { get; set; }

    public int? isOld { get; set; }

    [StringLength(50)]
    public string? chequeStatus { get; set; }

    [StringLength(50)]
    public string? chequeStatus_againstReturn { get; set; }

    [StringLength(250)]
    public string? fileName { get; set; }

    [StringLength(500)]
    public string? filePath { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ChallanNo { get; set; }

    public int? DepartmentID { get; set; }

    public int? isDeleted { get; set; }

    public bool? isFinanceVerified { get; set; }

    public bool? isPriorityHigh { get; set; }
}
