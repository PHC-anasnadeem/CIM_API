using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class vw_Legal_Complaint_List
{
    [StringLength(50)]
    [Unicode(false)]
    public string? PHCComplaintNo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? District { get; set; }
}
