using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetAllCensusDataForSearchInNewAppRepository : BaseRepository<vw_GetAllCensusDataForSearchInNewApp>, Ivw_GetAllCensusDataForSearchInNewAppRepository
{
 public vw_GetAllCensusDataForSearchInNewAppRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
