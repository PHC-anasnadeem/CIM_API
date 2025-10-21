using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblDistrictWise_CategoryWiseTrainingReport
{
    [Key]
    public int ID { get; set; }

    public string? DistrictName { get; set; }

    public string? title { get; set; }

    public int value { get; set; }
}
