using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class EM_Title
{
    [Key]
    public long EM_TitleID { get; set; }

    public string EM_TitleName { get; set; } = null!;

    public bool? IsActive { get; set; }
}
