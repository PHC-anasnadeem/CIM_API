using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobileTeam_BKP_20SEP2022Repository : BaseRepository<tblMobileTeam_BKP_20SEP2022>, ItblMobileTeam_BKP_20SEP2022Repository
{
 public tblMobileTeam_BKP_20SEP2022Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
