using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblLicenseFee")]
public partial class tblLicenseFee
{
    [Key]
    public int recID { get; set; }

    [StringLength(100)]
    public string? hceType { get; set; }

    [StringLength(100)]
    public string? hcesubType { get; set; }

    public double? regFee { get; set; }

    public double? plFee { get; set; }

    public double? rlFee { get; set; }

    public double? rl_renewFee { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? fromDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? toDate { get; set; }

    public int? bedsStartLimit { get; set; }

    public int? bedsEndLimit { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? insertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? insertedDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? editedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }

    public bool? isActive { get; set; }

    public int? oldReferenceID { get; set; }
}
