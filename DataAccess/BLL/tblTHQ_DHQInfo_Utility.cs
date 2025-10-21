using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblTHQ_DHQInfo_Utility
{
    [Key]
    public long ID { get; set; }

    public long THQ_DHQInfoID { get; set; }

    public long THQ_DHQUtilityID { get; set; }

    public bool? isAvailable { get; set; }

    public bool? isFunctional { get; set; }

    [ForeignKey("THQ_DHQInfoID")]
    [InverseProperty("tblTHQ_DHQInfo_Utility")]
    public virtual tblTHQ_DHQInformation THQ_DHQInfo { get; set; } = null!;

    [ForeignKey("THQ_DHQUtilityID")]
    [InverseProperty("tblTHQ_DHQInfo_Utility")]
    public virtual tblTHQ_DHQUtility THQ_DHQUtility { get; set; } = null!;
}
