using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class LAP_Services_Import_Data
{
    public int RegistrationID { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? PHCRegistrationNo { get; set; }

    [StringLength(150)]
    public string? Department { get; set; }

    [StringLength(4000)]
    public string? ServicesDesc { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? InsertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? InsertedDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? editedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }

    public long? row_num { get; set; }
}
