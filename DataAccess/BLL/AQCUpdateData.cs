using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
[Table("AQCUpdateData")]
public partial class AQCUpdateData
{
    public double? phcQuackSealedNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? sealedDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? rpt_ReceivedDate { get; set; }

    [StringLength(255)]
    public string? sourceName { get; set; }

    [StringLength(255)]
    public string? sourceDesignation { get; set; }

    [StringLength(255)]
    public string? sourceAddress { get; set; }

    [StringLength(255)]
    public string? sourceEmail { get; set; }

    [StringLength(255)]
    public string? sourceContact { get; set; }

    [StringLength(255)]
    public string? sourceDistrict { get; set; }

    [StringLength(255)]
    public string? sourceDistrict_Other { get; set; }

    [StringLength(255)]
    public string? sourceLocation { get; set; }

    [StringLength(255)]
    public string? sourceComments { get; set; }

    [StringLength(255)]
    public string? quackName { get; set; }

    [StringLength(255)]
    public string? quackFName { get; set; }

    [StringLength(255)]
    public string? quackCNIC { get; set; }

    [StringLength(255)]
    public string? quackClincName { get; set; }

    [StringLength(255)]
    public string? quackClinicAddress { get; set; }

    [StringLength(255)]
    public string? quackDistrict { get; set; }

    [StringLength(255)]
    public string? quackDistrict_Other { get; set; }

    [StringLength(255)]
    public string? quackLocaation { get; set; }

    [StringLength(255)]
    public string? quackPracticingField { get; set; }

    [StringLength(255)]
    public string? isDeSealingRequestReceived { get; set; }

    [StringLength(255)]
    public string? deSealingRequestDate { get; set; }

    [StringLength(255)]
    public string? quackResidentialAdd { get; set; }

    [StringLength(255)]
    public string? quackContactNo { get; set; }

    [StringLength(255)]
    public string? iscourtCase { get; set; }

    [StringLength(255)]
    public string? courtCaseNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? hearingDate { get; set; }

    [StringLength(255)]
    public string? adjournedHearingDt1 { get; set; }

    [StringLength(255)]
    public string? adjournedHearingDt2 { get; set; }

    [StringLength(255)]
    public string? adjournedHearingDt3 { get; set; }

    [StringLength(255)]
    public string? adjournedHearingDt4 { get; set; }

    [StringLength(255)]
    public string? adjournedHearingDt5 { get; set; }

    [StringLength(255)]
    public string? adjournedHearingDt6 { get; set; }

    [StringLength(255)]
    public string? quackComment { get; set; }

    [StringLength(255)]
    public string? isFineImposed { get; set; }

    [StringLength(255)]
    public string? noFineImposedReason { get; set; }

    public double? fineImposed { get; set; }

    public double? fineDeposited { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? depositedDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? deSealingDate { get; set; }

    [StringLength(255)]
    public string? evidenceMaterial { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? witnessName1 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? witnessAddress1 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? witnessName2 { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? witnessAddress2 { get; set; }

    [StringLength(255)]
    public string? insertedBy { get; set; }

    [StringLength(255)]
    public string? insertedDate { get; set; }

    [StringLength(255)]
    public string? editedBy { get; set; }

    [StringLength(255)]
    public string? editedDate { get; set; }

    [StringLength(255)]
    public string? isDeleted { get; set; }

    public double? FKHcsp_DatabaseID { get; set; }
}
