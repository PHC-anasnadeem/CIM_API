using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
[Table("tblQuackSealedRegister")]
[Index("FinalID", Name = "NonClusteredIndex-20201028-130205")]
public partial class tblQuackSealedRegister
{
    public int recID { get; set; }

    [StringLength(150)]
    public string? phcQuackSealedNo { get; set; }

    [StringLength(50)]
    public string? sealedDate { get; set; }

    [StringLength(50)]
    public string? rpt_ReceivedDate { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? sourceName { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? sourceDesignation { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? sourceAddress { get; set; }

    [StringLength(150)]
    public string? sourceEmail { get; set; }

    [StringLength(150)]
    public string? sourceContact { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? sourceDistrict { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? sourceDistrict_Other { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? sourceLocation { get; set; }

    [StringLength(3000)]
    [Unicode(false)]
    public string? sourceComments { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? quackName { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? quackFName { get; set; }

    [StringLength(50)]
    public string? quackCNIC { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? quackClincName { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? quackClinicAddress { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? quackDistrict { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? quackDistrict_Other { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? quackLocation { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? quackPracticingField { get; set; }

    public bool? isDeSealingRequestReceived { get; set; }

    [StringLength(50)]
    public string? deSealingRequestDate { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? quackResidentialAdd { get; set; }

    [StringLength(150)]
    public string? quackContactNo { get; set; }

    public bool? iscourtCase { get; set; }

    [StringLength(250)]
    public string? courtCaseNo { get; set; }

    [StringLength(50)]
    public string? hearingDate { get; set; }

    [StringLength(50)]
    public string? adjournedHearingDt1 { get; set; }

    [StringLength(50)]
    public string? adjournedHearingDt2 { get; set; }

    [StringLength(50)]
    public string? adjournedHearingDt3 { get; set; }

    [StringLength(50)]
    public string? adjournedHearingDt4 { get; set; }

    [StringLength(50)]
    public string? adjournedHearingDt5 { get; set; }

    [StringLength(50)]
    public string? adjournedHearingDt6 { get; set; }

    [StringLength(3000)]
    [Unicode(false)]
    public string? quackComment { get; set; }

    public bool? isFineImposed { get; set; }

    public double? fineDeposited { get; set; }

    [StringLength(50)]
    public string? depositedDate { get; set; }

    [StringLength(50)]
    public string? deSealingDate { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? evidenceMaterial { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? witnessName1 { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? witnessAddress1 { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? witnessName2 { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? witnessAddress2 { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? insertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? insertedDate { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? editedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }

    public bool? isDeleted { get; set; }

    public double? fineImposed { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? noFineImposedReason { get; set; }

    public int? FKHcsp_DatabaseID { get; set; }

    public int? FinalID { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? SealingOfficer { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? SealingType { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? SealedBy { get; set; }

    public int? CourtID { get; set; }

    public bool? isEntryVerified { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? EntryVerifiedBy { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? RequestMode { get; set; }

    [StringLength(50)]
    public string? deSealingRequestDate2 { get; set; }

    [StringLength(50)]
    public string? deSealingRequestDate3 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? RequestMode2 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? RequestMode3 { get; set; }

    [StringLength(3000)]
    [Unicode(false)]
    public string? hearingComment { get; set; }

    [StringLength(3000)]
    [Unicode(false)]
    public string? adjournedHearing1Comment { get; set; }

    [StringLength(3000)]
    [Unicode(false)]
    public string? adjournedHearing2Comment { get; set; }

    [StringLength(3000)]
    [Unicode(false)]
    public string? adjournedHearing3Comment { get; set; }

    [StringLength(3000)]
    [Unicode(false)]
    public string? adjournedHearing4Comment { get; set; }

    [StringLength(3000)]
    [Unicode(false)]
    public string? adjournedHearing5Comment { get; set; }

    [StringLength(3000)]
    [Unicode(false)]
    public string? adjournedHearing6Comment { get; set; }

    public int? actionType { get; set; }

    public int? fineDiscountedBy { get; set; }

    public double? fineDiscounted { get; set; }

    public int? fineExoneratedBy { get; set; }

    public int? IsWebEnabled { get; set; }

    public int? isMoveToMobile { get; set; }

    [StringLength(50)]
    public string? hearingStatus { get; set; }

    [StringLength(50)]
    public string? adjournedHearing1Status { get; set; }

    [StringLength(50)]
    public string? adjournedHearing2Status { get; set; }

    [StringLength(50)]
    public string? adjournedHearing3Status { get; set; }

    [StringLength(50)]
    public string? adjournedHearing4Status { get; set; }

    [StringLength(50)]
    public string? adjournedHearing5Status { get; set; }

    [StringLength(50)]
    public string? adjournedHearing6Status { get; set; }

    public int? isSync { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? SyncDate { get; set; }

    public string? CommentsForDBA { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? quackName_2 { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? quackFName_2 { get; set; }

    [StringLength(50)]
    public string? quackCNIC_2 { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? quackDistrict_Person_2 { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? quackResidentialAdd_2 { get; set; }

    [StringLength(150)]
    public string? quackContactNo_2 { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? quackPracticingField_2 { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? quackDistrict_Person_1 { get; set; }

    public bool? FineCollectedBeforeChallan { get; set; }
}
