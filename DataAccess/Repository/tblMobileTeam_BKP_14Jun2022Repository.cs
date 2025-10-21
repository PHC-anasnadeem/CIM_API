using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobileTeam_BKP_14Jun2022Repository : BaseRepository<tblMobileTeam_BKP_14Jun2022>, ItblMobileTeam_BKP_14Jun2022Repository
{
 public tblMobileTeam_BKP_14Jun2022Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
