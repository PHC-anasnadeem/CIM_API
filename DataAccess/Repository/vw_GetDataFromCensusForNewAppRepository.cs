using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetDataFromCensusForNewAppRepository : BaseRepository<vw_GetDataFromCensusForNewApp>, Ivw_GetDataFromCensusForNewAppRepository
{
 public vw_GetDataFromCensusForNewAppRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
