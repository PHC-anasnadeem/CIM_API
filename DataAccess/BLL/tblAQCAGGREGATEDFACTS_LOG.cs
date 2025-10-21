using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblAQCAGGREGATEDFACTS_LOG
{
    [Key]
    public int SrNo { get; set; }

    public string? SP_Name { get; set; }

    public string? LastRunStatus { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LastRunDateTime { get; set; }

    public string? RefreshBy { get; set; }
}
