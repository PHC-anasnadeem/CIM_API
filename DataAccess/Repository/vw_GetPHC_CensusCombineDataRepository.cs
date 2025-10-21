using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetPHC_CensusCombineDataRepository : BaseRepository<vw_GetPHC_CensusCombineData>, Ivw_GetPHC_CensusCombineDataRepository
{
 public vw_GetPHC_CensusCombineDataRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
