using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblQuackRegister_Transaction
{
    [Key]
    public long PKQuackRegister_TransID { get; set; }

    public int? sourceRecID { get; set; }

    public int? call_regID { get; set; }

    public int? FKQuackRegister_recID { get; set; }

    [StringLength(150)]
    public string? quackFileNo { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? quackName { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? quackClinic { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? quackWorkingSince { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? quackAddress { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? quackStreet { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? quackMohalla { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? quackTehsil { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? quackCity { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? quackDistrict { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? quackDistrict_other { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? quackMobile { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? quackLandLine { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? quackFeatures { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? submitted_Date { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? submitted_Time { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? infoScope { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? infoStatus { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? referrdTo { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? referrdDate { get; set; }

    [StringLength(3000)]
    [Unicode(false)]
    public string? followUP { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? insertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? insertedDate { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? editedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }

    public bool? isDeleted { get; set; }

    public int? FKHcsp_DatabaseID { get; set; }
}
