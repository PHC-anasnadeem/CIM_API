using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

public partial class tblHCSPLegalDecided_PendingCases
{
    [Key]
    public int ID { get; set; }

    public int Decided { get; set; }

    public int Pending { get; set; }
}
