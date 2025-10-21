using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblNewsEventYear")]
public partial class tblNewsEventYear
{
    [Key]
    public int ID { get; set; }

    public int NewsEventYear { get; set; }
}
