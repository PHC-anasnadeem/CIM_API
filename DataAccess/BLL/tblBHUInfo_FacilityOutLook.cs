using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblBHUInfo_FacilityOutLook
{
    [Key]
    public long ID { get; set; }

    public long BHUInfoID { get; set; }

    public long BHUFacilityOutLookID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Available { get; set; }

    public bool? isGood { get; set; }

    public bool? isAverage { get; set; }

    public bool? isPoor { get; set; }
}
