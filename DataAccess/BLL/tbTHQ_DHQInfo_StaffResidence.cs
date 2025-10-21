using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tbTHQ_DHQInfo_StaffResidence
{
    [Key]
    public long ID { get; set; }

    public long THQ_DHQInfoID { get; set; }

    public long THQ_DHQStaffResidenceID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string ResidenceAvailable { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string ResidenceOccupied { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string PhysicalResidenceStatus { get; set; } = null!;

    public string? Remarks { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PhysicalResidenceStatus_NotResidable { get; set; }

    [ForeignKey("THQ_DHQInfoID")]
    [InverseProperty("tbTHQ_DHQInfo_StaffResidence")]
    public virtual tblTHQ_DHQInformation THQ_DHQInfo { get; set; } = null!;

    [ForeignKey("THQ_DHQStaffResidenceID")]
    [InverseProperty("tbTHQ_DHQInfo_StaffResidence")]
    public virtual tblTHQ_DHQStaffResidence THQ_DHQStaffResidence { get; set; } = null!;
}
