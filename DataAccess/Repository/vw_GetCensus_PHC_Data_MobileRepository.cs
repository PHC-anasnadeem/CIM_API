using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetCensus_PHC_Data_MobileRepository : BaseRepository<vw_GetCensus_PHC_Data_Mobile>, Ivw_GetCensus_PHC_Data_MobileRepository
{
 public vw_GetCensus_PHC_Data_MobileRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
