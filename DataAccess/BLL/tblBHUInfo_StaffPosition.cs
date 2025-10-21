using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblBHUInfo_StaffPosition
{
    [Key]
    public long ID { get; set; }

    public long BHUInfoID { get; set; }

    public long BHUStaffPositionID { get; set; }

    public int? Sanctioned { get; set; }

    public int? Filled { get; set; }

    public int? Vacant { get; set; }

    [Unicode(false)]
    public string? GeneralDuty { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? VacantFrom { get; set; }
}
