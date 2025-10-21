using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblDeRegistrationRequest")]
public partial class tblDeRegistrationRequest
{
    [Key]
    public long PKDeRegistrationRequest { get; set; }

    public long? PlanOID { get; set; }

    [StringLength(200)]
    public string? PHCRegistrationNumber { get; set; }

    [StringLength(200)]
    public string? Source { get; set; }

    [StringLength(1000)]
    public string? Reason { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedDate { get; set; }

    public long? CreatedBy { get; set; }

    public long? ModifiedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ModifiedDate { get; set; }

    [StringLength(1000)]
    public string? HCEName { get; set; }

    [StringLength(1000)]
    public string? HCEAddress { get; set; }

    [StringLength(200)]
    public string? HCELocation { get; set; }

    [StringLength(200)]
    public string? Representative { get; set; }

    [StringLength(200)]
    public string? PhoneNo { get; set; }

    public bool? isDeRegistered { get; set; }
}
