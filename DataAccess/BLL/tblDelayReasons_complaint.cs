using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class tblDelayReasons_complaint
{
    [StringLength(150)]
    [Unicode(false)]
    public string? Reason { get; set; }
}
