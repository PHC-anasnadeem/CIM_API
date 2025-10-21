namespace CIM_Api.Models
{
    public class ShowMessage
    {
        public int? MID { get; set; }
        public string MText { get; set; }
        public bool? isEdit { get; set; }
        public bool? isStat { get; set; }
        public int? UserID { get; set; }
        public int? RoleID { get; set; }
        public string RoleName { get; set; }
        public string key { get; set; }
        public string FTPBaseUrl { get; set; }
        public string FTPUser { get; set; }
        public string FTPPass { get; set; }
    }
}
