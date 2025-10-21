using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblTHQ_DHQHumanResource
{
    [Key]
    public long THQ_DHQHumanResourceID { get; set; }

    public string THQ_DHQHumanResourceDesc { get; set; } = null!;

    [InverseProperty("THQ_DHQHumanResource")]
    public virtual ICollection<tblTHQ_DHQInfo_HumanResource> tblTHQ_DHQInfo_HumanResource { get; set; } = new List<tblTHQ_DHQInfo_HumanResource>();
}
