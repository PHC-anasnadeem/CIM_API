using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
[Table("tblUnRegisteredComplaintsCount")]
public partial class tblUnRegisteredComplaintsCount
{
    public int recID { get; set; }

    public int? totalUnregisteredComplaints { get; set; }

    [StringLength(50)]
    public string? lastUpdated_Date { get; set; }

    [StringLength(250)]
    public string? excelSheetName { get; set; }

    [StringLength(250)]
    public string? excelSheetPath { get; set; }

    [StringLength(150)]
    public string? insertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? insertedDate { get; set; }

    [StringLength(150)]
    public string? updatedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? updatedDate { get; set; }

    public int? isDeleted { get; set; }
}
