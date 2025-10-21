using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobileTeam_BKP_18FEB2022Repository : BaseRepository<tblMobileTeam_BKP_18FEB2022>, ItblMobileTeam_BKP_18FEB2022Repository
{
 public tblMobileTeam_BKP_18FEB2022Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
