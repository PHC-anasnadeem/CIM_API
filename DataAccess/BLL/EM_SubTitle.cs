using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class EM_SubTitle
{
    [Key]
    public long EM_SubTitleID { get; set; }

    [StringLength(250)]
    public string EM_SubTitleName { get; set; } = null!;

    public long? EM_TitleID { get; set; }
}
