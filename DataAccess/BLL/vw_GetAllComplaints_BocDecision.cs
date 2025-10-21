using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class vw_GetAllComplaints_BocDecision
{
    public int complaint_recID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PHCComplaintNo { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? ComplainMadetoHCE_Name { get; set; }

    public string? ImplementedCase { get; set; }

    public string? NonImplementedCase { get; set; }
}
