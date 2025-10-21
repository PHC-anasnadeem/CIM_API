using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblBHUStaffResidenceStatu
{
    [Key]
    public long BHUStaffResidenceStatusID { get; set; }

    public string BHUStaffResidenceStatusDesc { get; set; } = null!;
}
