using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetCensus_History_PHC_DataRepository : BaseRepository<vw_GetCensus_History_PHC_Data>, Ivw_GetCensus_History_PHC_DataRepository
{
 public vw_GetCensus_History_PHC_DataRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
