using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblDepartment")]
public partial class tblDepartment
{
    [Key]
    public long Dept_ID { get; set; }

    [StringLength(50)]
    public string Dept_Name { get; set; } = null!;

    [StringLength(50)]
    public string Dept_Code { get; set; } = null!;
}
