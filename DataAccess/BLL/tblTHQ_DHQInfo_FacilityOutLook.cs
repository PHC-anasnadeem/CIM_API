using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblTHQ_DHQInfo_FacilityOutLook
{
    [Key]
    public long ID { get; set; }

    public long THQ_DHQInfoID { get; set; }

    public long THQ_DHQFacilityOutLookID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Available { get; set; }

    public bool? isGood { get; set; }

    public bool? isAverage { get; set; }

    public bool? isPoor { get; set; }

    [ForeignKey("THQ_DHQFacilityOutLookID")]
    [InverseProperty("tblTHQ_DHQInfo_FacilityOutLook")]
    public virtual tblTHQ_DHQFacilityOutLook THQ_DHQFacilityOutLook { get; set; } = null!;

    [ForeignKey("THQ_DHQInfoID")]
    [InverseProperty("tblTHQ_DHQInfo_FacilityOutLook")]
    public virtual tblTHQ_DHQInformation THQ_DHQInfo { get; set; } = null!;
}
