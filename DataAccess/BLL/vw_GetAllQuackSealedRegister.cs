using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class vw_GetAllQuackSealedRegister
{
    public int complaint_recID { get; set; }

    public int complaintID { get; set; }

    [StringLength(150)]
    public string? PHCComplaintNo { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string ComplaintStatus { get; set; } = null!;

    [StringLength(150)]
    [Unicode(false)]
    public string? againstWhom { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ComplainMadetoHCE_Address { get; set; }

    [StringLength(150)]
    public string? ComplainMadetoHCE_PTCL { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? NatureofComplaint { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? licensing_RegNum { get; set; }

    [StringLength(50)]
    public string? licensing_RegDate { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? licensing_PlNum { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? licensing_PlDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplainantTehsil { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? ComplainMadetoHCE_Name { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? ComplainantDistrict { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? quackFName { get; set; }

    [StringLength(150)]
    public string? quackContactNo { get; set; }

    public double? fineImposed { get; set; }

    public double? fineDeposited { get; set; }

    [StringLength(50)]
    public string? CNIC { get; set; }
}
