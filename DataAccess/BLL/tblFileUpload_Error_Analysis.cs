using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblFileUpload_Error_Analysis
{
    [Key]
    public int FileError_ID { get; set; }

    public string? ex_Message { get; set; }

    public string? ex_InnerException { get; set; }

    public string? ex_StackTrace { get; set; }

    [StringLength(50)]
    public string? FileType { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }
}
