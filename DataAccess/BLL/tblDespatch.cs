using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
[Table("tblDespatch")]
public partial class tblDespatch
{
    public int recID { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? DespatchStatus { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? DespatchDate { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? DespatchTime { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Despatch_to_Name { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Despatch_to_Address { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Despatch_to_Designation { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Despatch_to_District { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Despatch_to_ContactNo { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CourierNo { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? DocumentType { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? DocumentSubject { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Document_PHCDocNo { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Number_of_Documents { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? PackageDetail { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? SenderName { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? SenderDepartment { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? EditedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditedDate { get; set; }

    public bool? IsDeleted { get; set; }

    public int? Record_Count { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Record_Type { get; set; }

    public int? Group_ID { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Despatch_Via { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Register_Number { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Table_Name { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Table_RecID { get; set; }
}
