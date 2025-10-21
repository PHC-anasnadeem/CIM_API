using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblFederalCouncil
{
    [Key]
    public int PKID { get; set; }

    [StringLength(50)]
    public string? CouncilName { get; set; }
}
