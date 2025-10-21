using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetCensus_PHC_Data_NEWRepository : BaseRepository<vw_GetCensus_PHC_Data_NEW>, Ivw_GetCensus_PHC_Data_NEWRepository
{
 public vw_GetCensus_PHC_Data_NEWRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
