using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblVenue
{
    [Key]
    public int PKVenueID { get; set; }

    public string VenueName { get; set; } = null!;
}
