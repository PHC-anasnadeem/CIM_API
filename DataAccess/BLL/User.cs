using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
[Table("User")]
public partial class User
{
    public long UserOID { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Username { get; set; } = null!;

    [StringLength(200)]
    [Unicode(false)]
    public string Password { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string FullName { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string? Email { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? PhoneNo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? MobileNo { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Address { get; set; }

    public bool IsPHCMember { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Designation { get; set; }

    public long Role { get; set; }

    public bool Active { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedDate { get; set; }

    public long CreatedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ModifiedDate { get; set; }

    public long? ModifiedBy { get; set; }

    [Unicode(false)]
    public string? SpecialityArea { get; set; }

    [Unicode(false)]
    public string? FilePath { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? FatherName { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? PhoneNo2 { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? MobileNo2 { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? District { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Gender { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Age { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? CNIC { get; set; }

    [StringLength(300)]
    [Unicode(false)]
    public string? ResidentialAddress { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? UserType { get; set; }
}
