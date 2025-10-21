using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblTHQ_DHQAlliedInstitute
{
    [Key]
    public long THQ_DHQAlliedInstituteID { get; set; }

    public string THQ_DHQAlliedInstituteDesc { get; set; } = null!;

    [InverseProperty("THQ_DHQAlliedInstitute")]
    public virtual ICollection<tblTHQ_DHQInfo_AlliedInstitute> tblTHQ_DHQInfo_AlliedInstitute { get; set; } = new List<tblTHQ_DHQInfo_AlliedInstitute>();
}
