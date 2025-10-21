using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblHce_Offsite
{
    [Key]
    public int hceOffsite_recID { get; set; }

    public int hec_recID { get; set; }

    public int? hecID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? OffsiteHceType1 { get; set; }

    [StringLength(10)]
    public string? OffsiteHceName1 { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? offsiteAddress1 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? offisiteCity1 { get; set; }

    public int? offsiteBedCapacity1 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? offsiteTelephone1 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? offsiteFax1 { get; set; }

    [StringLength(1000)]
    [Unicode(false)]
    public string? offsiteServices1 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? OffsiteHceType2 { get; set; }

    [StringLength(10)]
    public string? OffsiteHceName2 { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? offsiteAddress2 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? offisiteCity2 { get; set; }

    public int? offsiteBedCapacity2 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? offsiteTelephone2 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? offsiteFax2 { get; set; }

    [StringLength(1000)]
    [Unicode(false)]
    public string? offsiteServices2 { get; set; }
}
