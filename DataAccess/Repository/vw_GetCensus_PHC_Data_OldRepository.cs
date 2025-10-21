using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetCensus_PHC_Data_OldRepository : BaseRepository<vw_GetCensus_PHC_Data_Old>, Ivw_GetCensus_PHC_Data_OldRepository
{
 public vw_GetCensus_PHC_Data_OldRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
