using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class vw_GetAllComplaints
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

    [StringLength(8000)]
    [Unicode(false)]
    public string? ComplainMadetoHCE_Name { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ComplainMadetoHCE_Address { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplainMadetoHCE_PTCL { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? againstWhom { get; set; }

    [Unicode(false)]
    public string? NatureofComplaint { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? licensing_RegNum { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? licensing_RegDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? licensing_PlNum { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? licensing_PlDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplainantDistrict { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplainantTehsil { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Facility_Type { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? phcLicenseType { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? CNIC { get; set; }
}
