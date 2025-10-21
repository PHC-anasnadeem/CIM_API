using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblQuackSource_Transaction
{
    [Key]
    public long PKQuackSource_TransID { get; set; }

    public int? call_regID { get; set; }

    public int? FKQuackSource_recID { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? sourceCategory { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? sourceName { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? sourceOrgName { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? sourceProfession { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? sourceDesignation { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? sourceCNIC { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? sourceMobile { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? sourceCLInumber { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? sourceEmail { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? sourceHCEname { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? sourceDistrict { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? sourceDistrict_other { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? sourceAddress { get; set; }

    [StringLength(3000)]
    [Unicode(false)]
    public string? sourceQuestion { get; set; }

    public int? sourceCallCount { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? news_Date { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? submitted_Date { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? submitted_Time { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? infoStatus { get; set; }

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

    [StringLength(100)]
    public string? refferedComplaintID { get; set; }
}
