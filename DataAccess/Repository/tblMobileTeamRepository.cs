using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobileTeamRepository : BaseRepository<tblMobileTeam>, ItblMobileTeamRepository
{
 public tblMobileTeamRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
