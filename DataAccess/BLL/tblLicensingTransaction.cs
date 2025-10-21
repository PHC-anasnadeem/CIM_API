using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblLicensingTransaction")]
public partial class tblLicensingTransaction
{
    [Key]
    public int TransactionID { get; set; }

    public int? Hcsp_recID { get; set; }

    public int? hce_recID { get; set; }

    public int? registration_recID { get; set; }

    [StringLength(250)]
    public string? app_User_Status { get; set; }

    [StringLength(250)]
    public string? app_Admin_Status { get; set; }

    [StringLength(50)]
    public string? transationDate { get; set; }

    [StringLength(50)]
    public string? appScope { get; set; }

    [StringLength(50)]
    public string? statusResponsibility { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? module { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? status_Type { get; set; }

    public bool? isApplicable { get; set; }

    [StringLength(150)]
    public string? insertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? insertedDate { get; set; }

    [StringLength(150)]
    public string? editedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }

    public bool? isDeleted { get; set; }

    [StringLength(2000)]
    public string? Comment { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? submittedDocs { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? missingDocs { get; set; }

    public bool? isAllDocs_Completed { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? status_Admin { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? status_Label { get; set; }
}
