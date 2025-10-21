using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tbBHUInfo_ResidenceStatus
{
    [Key]
    public long ID { get; set; }

    public long BHUInfoID { get; set; }

    public long BHUStaffResidenceStatusID { get; set; }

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
}
