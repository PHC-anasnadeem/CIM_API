using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class tblMSDS_RequestType
{
    public int PKMSDS_RequestTypeID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string MSDS_RequestDesc { get; set; } = null!;

    public int? isDeleted { get; set; }
}
