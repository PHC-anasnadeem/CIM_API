using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblTHQ_DHQInfo_AlliedInstitute
{
    [Key]
    public long ID { get; set; }

    public long THQ_DHQInfoID { get; set; }

    public long THQ_DHQAlliedInstituteID { get; set; }

    public bool? isAvailable { get; set; }

    public bool? isFunctional { get; set; }

    [ForeignKey("THQ_DHQAlliedInstituteID")]
    [InverseProperty("tblTHQ_DHQInfo_AlliedInstitute")]
    public virtual tblTHQ_DHQAlliedInstitute THQ_DHQAlliedInstitute { get; set; } = null!;

    [ForeignKey("THQ_DHQInfoID")]
    [InverseProperty("tblTHQ_DHQInfo_AlliedInstitute")]
    public virtual tblTHQ_DHQInformation THQ_DHQInfo { get; set; } = null!;
}
