using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class LAP_Owner_Import_Data
{
    public int hce_recID { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? PHCProvisionalLicenseNo { get; set; }

    public int Owner_Title_ID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceOwnerTitle { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceOwnerName { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? hceOwnerAddress { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? hceOwnerMailingAddress { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceOwnerTown { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceOwnerCity { get; set; }

    public int Owner_City_ID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceOwnerTelephone { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceOwnerMobile { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceOwnerFax { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceOwnerEmail { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceOwnerContactPerson { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceOwnerContactPersonTitle { get; set; }

    public int Contact_Person_Title_ID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceOwnerContactPersonTelephone { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceOwnerContactPersonFax { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceOwnerContactPersonEmail { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceOwnerContactPersonMobile { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceOwnerContactPersonHold { get; set; }

    public int ContactPersonHold_ID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? hceOwnerContactPersonDesignation { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }
}
