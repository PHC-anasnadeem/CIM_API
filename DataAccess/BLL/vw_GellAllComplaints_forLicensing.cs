using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class vw_GellAllComplaints_forLicensing
{
    public int complaint_recID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? complaintID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PHCComplaintNo { get; set; }

    [StringLength(100)]
    public string? ComplaintStatus { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? ComplainMadetoHCE_Name { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ComplainMadetoHCE_Address { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplainMadetoHCE_PTCL { get; set; }

    public int? hcsp_recid { get; set; }
}
