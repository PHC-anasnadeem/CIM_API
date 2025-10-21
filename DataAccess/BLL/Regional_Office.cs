using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class Regional_Office
{
    [Key]
    public long Regional_OfficeID { get; set; }

    [StringLength(150)]
    public string Regional_OfficeName { get; set; } = null!;
}
