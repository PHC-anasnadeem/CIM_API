using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Table("tblLoginInfo")]
public partial class tblLoginInfo
{
    [Key]
    public int recID { get; set; }

    [StringLength(255)]
    public string loginID { get; set; } = null!;

    [StringLength(50)]
    public string? pwd { get; set; }

    public short? isactive { get; set; }

    [StringLength(255)]
    public string? privateQuestion { get; set; }

    [StringLength(255)]
    public string? answer { get; set; }

    [StringLength(50)]
    public string? user_Title { get; set; }

    [StringLength(50)]
    public string? user_Name { get; set; }

    [StringLength(255)]
    public string? user_Email { get; set; }

    [StringLength(255)]
    public string? HCE_Name { get; set; }

    [StringLength(50)]
    public string? HCE_contactPersonName { get; set; }

    [StringLength(50)]
    public string? HCE_contactPersonPhone { get; set; }

    [StringLength(255)]
    public string? HCE_mailingAddress { get; set; }

    public bool? Newsletter { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? UserType { get; set; }

    [Unicode(false)]
    public string? UserDept { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? UserRights { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? insertedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? insertedDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? editedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? editedDate { get; set; }

    public int? isDeleted { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? User_Designation { get; set; }

    public long? DepartmentID { get; set; }

    public int? LAPID { get; set; }

    [StringLength(500)]
    public string? comments { get; set; }

    public bool? is_Call_Right { get; set; }
}
