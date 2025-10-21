using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblNewsDocArchiveDetail_Trans
{
    [Key]
    public int NewsDocArchiveDetail_TransID { get; set; }

    public int? NewsDocArchiveDetailID { get; set; }

    public int? NewsDocArchiveMasterID { get; set; }

    public int NewsSourceID { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? NewsSourceDate { get; set; }

    public string? NewsSourceRemarks { get; set; }

    public string? NewsSourceDocName { get; set; }

    public string? NewsSourceDocPath { get; set; }

    public int? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    public int? EditedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EditedDate { get; set; }

    public bool? isDeleted { get; set; }
}
