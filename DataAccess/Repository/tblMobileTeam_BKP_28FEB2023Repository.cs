using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobileTeam_BKP_28FEB2023Repository : BaseRepository<tblMobileTeam_BKP_28FEB2023>, ItblMobileTeam_BKP_28FEB2023Repository
{
 public tblMobileTeam_BKP_28FEB2023Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
