using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblBHUInfo_Utility
{
    [Key]
    public long ID { get; set; }

    public long BHUInfoID { get; set; }

    public long BHUUtilityID { get; set; }

    public bool? isAvailable { get; set; }

    public bool? isFunctional { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Functional_NonFunctionalDate { get; set; }
}
