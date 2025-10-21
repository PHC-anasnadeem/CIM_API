using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class tblmobileteam_BKP_14FEB2023
{
    public int PKID { get; set; }

    public int TeamMemberID { get; set; }

    public int PlanCodeID { get; set; }
}
