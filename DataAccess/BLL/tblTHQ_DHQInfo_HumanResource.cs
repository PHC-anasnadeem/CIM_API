using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblTHQ_DHQInfo_HumanResource
{
    [Key]
    public long ID { get; set; }

    public long THQ_DHQInfoID { get; set; }

    public long THQ_DHQHumanResourceID { get; set; }

    public int? Sanctioned { get; set; }

    public int? Filled { get; set; }

    public int? Vacant { get; set; }

    [ForeignKey("THQ_DHQHumanResourceID")]
    [InverseProperty("tblTHQ_DHQInfo_HumanResource")]
    public virtual tblTHQ_DHQHumanResource THQ_DHQHumanResource { get; set; } = null!;

    [ForeignKey("THQ_DHQInfoID")]
    [InverseProperty("tblTHQ_DHQInfo_HumanResource")]
    public virtual tblTHQ_DHQInformation THQ_DHQInfo { get; set; } = null!;
}
