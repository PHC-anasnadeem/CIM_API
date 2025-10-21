using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblDivision_Punjab
{
    [Key]
    public int DivisionID { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string Division { get; set; } = null!;
}
