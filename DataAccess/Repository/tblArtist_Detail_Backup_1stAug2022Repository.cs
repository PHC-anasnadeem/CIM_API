using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblArtist_Detail_Backup_1stAug2022Repository : BaseRepository<tblArtist_Detail_Backup_1stAug2022>, ItblArtist_Detail_Backup_1stAug2022Repository
{
 public tblArtist_Detail_Backup_1stAug2022Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
