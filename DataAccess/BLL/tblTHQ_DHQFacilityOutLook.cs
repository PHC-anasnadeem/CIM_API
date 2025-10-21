using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblTHQ_DHQFacilityOutLook
{
    [Key]
    public long THQ_DHQFacilityOutLookID { get; set; }

    public string THQ_DHQFacilityOutLokkDesc { get; set; } = null!;

    [InverseProperty("THQ_DHQFacilityOutLook")]
    public virtual ICollection<tblTHQ_DHQInfo_FacilityOutLook> tblTHQ_DHQInfo_FacilityOutLook { get; set; } = new List<tblTHQ_DHQInfo_FacilityOutLook>();
}
