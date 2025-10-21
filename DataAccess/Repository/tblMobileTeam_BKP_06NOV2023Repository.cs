using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobileTeam_BKP_06NOV2023Repository : BaseRepository<tblMobileTeam_BKP_06NOV2023>, ItblMobileTeam_BKP_06NOV2023Repository
{
 public tblMobileTeam_BKP_06NOV2023Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
