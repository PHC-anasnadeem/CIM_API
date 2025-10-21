using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblMobileTeam")]
[Index("PKID", Name = "NonClusteredIndex-20180731-171351")]
public partial class tblMobileTeam
{
    [Key]
    public int PKID { get; set; }

    public int TeamMemberID { get; set; }

    public int PlanCodeID { get; set; }

    public bool? is_Active { get; set; }
}
