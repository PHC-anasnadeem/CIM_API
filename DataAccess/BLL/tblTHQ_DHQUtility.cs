using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblTHQ_DHQUtility
{
    [Key]
    public long THQ_DHQUtilityID { get; set; }

    public string THQ_DHQUtilityDesc { get; set; } = null!;

    [InverseProperty("THQ_DHQUtility")]
    public virtual ICollection<tblTHQ_DHQInfo_Utility> tblTHQ_DHQInfo_Utility { get; set; } = new List<tblTHQ_DHQInfo_Utility>();
}
