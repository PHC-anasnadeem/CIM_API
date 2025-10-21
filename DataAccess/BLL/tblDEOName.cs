using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblDEOName
{
    [Key]
    public int DOID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string DOName { get; set; } = null!;
}
