using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblFiles_From_Job
{
    [Key]
    public int recID { get; set; }

    public int? job_ID { get; set; }

    [StringLength(500)]
    public string? File_CV_Name { get; set; }
}
