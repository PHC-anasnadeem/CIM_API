using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.BLL;

[Keyless]
public partial class tblArtist_Detail_Backup_1stAug2022
{
    public int reciD { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? inventory_ID { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? work_Image { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? artist_Name { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? artist_DOB { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? artist_Death_Year { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? work_Title { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? work_Year { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? work_Size_Inch { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? work_Size_cm { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? material { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? orientation { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? art_Form { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? color { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? work_Image_Name { get; set; }

    public bool? is_Signed { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? sign_Location { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? work_Purchase_Date { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? purchased_Location { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? seller_Name { get; set; }

    public double? purchase_Price { get; set; }

    public double? current_Price { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? subject_Matter { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? work_Description { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? created_Date { get; set; }

    public bool? is_Active { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? work_Scale { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? catalogue_No { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? work_Image_Path { get; set; }
}
