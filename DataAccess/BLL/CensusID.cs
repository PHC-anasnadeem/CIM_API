using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("CensusID")]
public partial class CensusID
{
    [Key]
    public int pkid { get; set; }

    public int? final_id { get; set; }

    [Column("CensusID")]
    public int? CensusID1 { get; set; }
}
