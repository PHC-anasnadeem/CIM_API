using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblPhcLicenseType_SubType
{
    [Key]
    public int PKID_PhcLicenseType_SubType { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PhcLicenseType_SubType_Desc { get; set; }

    public bool isDeleted { get; set; }
}
