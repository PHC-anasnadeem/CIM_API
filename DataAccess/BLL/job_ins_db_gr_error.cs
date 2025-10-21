using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class job_ins_db_gr_error
{
    public int jb_error_id { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? db_name { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? error_desc { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? inserted_dte { get; set; }
}
