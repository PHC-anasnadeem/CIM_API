using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class LAP_External_Validation_Data
{
    public int hce_recID { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? PHCProvisionalLicenseNo { get; set; }

    [StringLength(6)]
    [Unicode(false)]
    public string Type { get; set; } = null!;

    [StringLength(500)]
    [Unicode(false)]
    public string? externalValidationAward { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }

    public int? isDeleted { get; set; }
}
