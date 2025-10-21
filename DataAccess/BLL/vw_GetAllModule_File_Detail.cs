using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class vw_GetAllModule_File_Detail
{
    public int iFileID { get; set; }

    [StringLength(9)]
    [Unicode(false)]
    public string Module { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? Section { get; set; }

    [StringLength(21)]
    [Unicode(false)]
    public string Table { get; set; } = null!;

    public int? ID { get; set; }

    [StringLength(150)]
    public string? Case_Number { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? FileType { get; set; }

    public string? FilePath { get; set; }

    [StringLength(1000)]
    public string? FileName { get; set; }
}
