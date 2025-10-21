using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblTHQ_DHQStaffResidence
{
    [Key]
    public long THQ_DHQStaffResidenceID { get; set; }

    public string THQ_DHQStaffResidenceDesc { get; set; } = null!;

    [InverseProperty("THQ_DHQStaffResidence")]
    public virtual ICollection<tbTHQ_DHQInfo_StaffResidence> tbTHQ_DHQInfo_StaffResidence { get; set; } = new List<tbTHQ_DHQInfo_StaffResidence>();
}
