using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblDistrictWiseTrainingReport")]
public partial class tblDistrictWiseTrainingReport
{
    [Key]
    public int ID { get; set; }

    public string? title { get; set; }

    public int value { get; set; }
}
