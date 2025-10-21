using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class tblJobChallanUpload_Detail
{
    public int recID { get; set; }

    [StringLength(100)]
    public string? challanNum { get; set; }

    [StringLength(100)]
    public string? challanFile { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? insertedDate { get; set; }

    public bool? isDeleted { get; set; }

    public int? job_ID { get; set; }
}
