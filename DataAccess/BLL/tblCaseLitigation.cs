using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblCaseLitigation")]
public partial class tblCaseLitigation
{
    [Key]
    public int CaseLitigationID { get; set; }

    public int CourtID { get; set; }

    public int FileNo { get; set; }

    public int DirectorateID { get; set; }

    public int CounselID { get; set; }

    public int DistrictID { get; set; }

    public int TehsilID { get; set; }

    public int StageID { get; set; }

    public bool? InterimRelief { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InterimReleifDate { get; set; }

    public string? Remarks { get; set; }

    public int InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime InsertedDate { get; set; }

    public int? EditedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditedDate { get; set; }

    [StringLength(50)]
    public string? ReferenceNo { get; set; }

    public string? CaseTitle { get; set; }

    public string? CaseNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CaseReceivedDate { get; set; }

    public bool? isDeleted { get; set; }

    public bool? isFileComplete { get; set; }

    [StringLength(250)]
    public string? DirectionalTitle { get; set; }

    public string? DirectionalDetail { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DirectionalDate { get; set; }

    public bool? isFileNotComplete { get; set; }

    public bool? isDirectionalAlertCount { get; set; }

    public int? DisposalMethodID { get; set; }

    [StringLength(50)]
    public string? PO_Number { get; set; }

    public double? Professional_Fee { get; set; }

    public double? Expense { get; set; }

    public int FK_District_Other_ID { get; set; }

    public int? FK_CaseCategory { get; set; }

    public int? FK_DisposalNature { get; set; }

    public int? FK_InterimRelief { get; set; }
}
