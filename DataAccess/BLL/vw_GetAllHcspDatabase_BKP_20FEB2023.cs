using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class vw_GetAllHcspDatabase_BKP_20FEB2023
{
    public int complaint_recID { get; set; }

    public int complaintID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PHCComplaintNo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplaintStatus { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? againstWhom { get; set; }

    public string? ComplainMadetoHCE_Address { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplainMadetoHCE_PTCL { get; set; }

    [StringLength(22)]
    [Unicode(false)]
    public string NatureofComplaint { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? licensing_RegNum { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? licensing_RegDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplainantTehsil { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? licensing_PlNum { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? licensing_PlDate { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ComplainMadetoHCE_Name { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplainantDistrict { get; set; }
}
