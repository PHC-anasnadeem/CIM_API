using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class LAP_BuildingPlan_Import_Data
{
    public int hce_recID { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? PHCProvisionalLicenseNo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceAvailableBuildingPlan { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceIsRemodlingIn5yr { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceFloors { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceAreaSqFt { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceParkingSqFt { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceGenerator { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceChiller { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }

    public int? isDeleted { get; set; }
}
