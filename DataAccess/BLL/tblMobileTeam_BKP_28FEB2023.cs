using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class tblMobileTeam_BKP_28FEB2023
{
    public int PKID { get; set; }

    public int TeamMemberID { get; set; }

    public int PlanCodeID { get; set; }
}
