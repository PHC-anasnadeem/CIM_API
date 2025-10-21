using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class vw_lics_data
{
    public int hcsp_recID { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ComplainMadetoHCE_Name { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? orgtype { get; set; }

    public string? ComplainMadetoHCE_Address { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplainMadetoHCE_PTCL { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplainMadetoHCE_InchargeMobile { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? ComplainMadetoHCE_Email { get; set; }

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
    public string? PhcLicenseType { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Facility_Type { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplainMadetoHCE_District { get; set; }
}
