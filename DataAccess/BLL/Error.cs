using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
[Table("Error")]
public partial class Error
{
    [Unicode(false)]
    public string? error_num { get; set; }

    [Unicode(false)]
    public string? error_msg { get; set; }
}
