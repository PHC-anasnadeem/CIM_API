using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetAllCensusDataForSearchInNewAppFinalRepository : BaseRepository<vw_GetAllCensusDataForSearchInNewAppFinal>, Ivw_GetAllCensusDataForSearchInNewAppFinalRepository
{
 public vw_GetAllCensusDataForSearchInNewAppFinalRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
