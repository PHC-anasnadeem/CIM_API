using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblBHUStaffPosition")]
public partial class tblBHUStaffPosition
{
    [Key]
    public long BHUStaffPositionID { get; set; }

    public string BHUStaffPositionDesc { get; set; } = null!;
}
