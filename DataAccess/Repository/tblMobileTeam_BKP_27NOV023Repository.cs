using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobileTeam_BKP_27NOV023Repository : BaseRepository<tblMobileTeam_BKP_27NOV023>, ItblMobileTeam_BKP_27NOV023Repository
{
 public tblMobileTeam_BKP_27NOV023Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
