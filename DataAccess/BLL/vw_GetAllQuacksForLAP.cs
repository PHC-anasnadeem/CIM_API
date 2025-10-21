using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class vw_GetAllQuacksForLAP
{
    public int recID { get; set; }

    [StringLength(150)]
    public string? phcQuackSealedNo { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string QuackStatus { get; set; } = null!;

    [StringLength(150)]
    [Unicode(false)]
    public string? quackName { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? quackClinicAddress { get; set; }

    [StringLength(150)]
    public string? quackContactNo { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? NatureofQuack { get; set; }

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
    public string? Tehsil { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? quackClincName { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? quackDistrict { get; set; }

    [StringLength(50)]
    public string? quackCNIC { get; set; }
}
