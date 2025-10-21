using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblComplaint_caseReport
{
    [Key]
    public int caseReport_recID { get; set; }

    public int? complaint_recID { get; set; }

    [StringLength(50)]
    public string? PHCComplaintNo { get; set; }

    [StringLength(100)]
    public string? disposalNote_fileName { get; set; }

    [StringLength(250)]
    public string? dismissalGround { get; set; }

    [StringLength(100)]
    public string? caseReport_fileName { get; set; }

    [StringLength(50)]
    public string? presentedSMSC_date1 { get; set; }

    [StringLength(50)]
    public string? presentedSMSC_date2 { get; set; }

    [StringLength(50)]
    public string? presentedSMSC_date3 { get; set; }

    [StringLength(50)]
    public string? presentedSMSC_date4 { get; set; }

    [StringLength(50)]
    public string? presentedSMSC_date5 { get; set; }

    public string? CMSC_recommendation { get; set; }

    [StringLength(100)]
    public string? insertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? insertedDate { get; set; }

    [StringLength(100)]
    public string? editedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }

    public bool? isDeleted { get; set; }
}
