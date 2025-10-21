using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class APILog
{
    [Key]
    public long LogsId { get; set; }

    public string? Description { get; set; }

    public string? Request { get; set; }

    public string? Response { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? IPAddress { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? RequestDate { get; set; }
}
