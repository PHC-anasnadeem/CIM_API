using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class LAP_HCE_Training
{
    [StringLength(50)]
    public string FileNo { get; set; } = null!;

    public int Training_ID { get; set; }

    public int PWS_Rec_ID { get; set; }

    [StringLength(50)]
    public string? PhcRegistrationNo { get; set; }

    [StringLength(15)]
    [Unicode(false)]
    public string Licensing_Master_OID { get; set; } = null!;

    public int? Category_ID { get; set; }

    [StringLength(50)]
    public string Sub_Category { get; set; } = null!;

    public int Sub_Category_ID { get; set; }

    public int? TrainingTypeID { get; set; }

    public string Venue { get; set; } = null!;

    public int Venue_ID { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime StartDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime EndDate { get; set; }

    public int Facilitator_ID { get; set; }

    public bool is_Active { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string Inserted_Type { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime Inserted_Date { get; set; }
}
