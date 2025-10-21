using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblConfiguration")]
public partial class tblConfiguration
{
    [Key]
    public int PKConfiguration { get; set; }

    [Unicode(false)]
    public string? ConfigOption { get; set; }

    [Unicode(false)]
    public string? ConfigValue { get; set; }

    [Unicode(false)]
    public string? Description { get; set; }
}
