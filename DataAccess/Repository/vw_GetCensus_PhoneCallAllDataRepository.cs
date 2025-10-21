using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetCensus_PhoneCallAllDataRepository : BaseRepository<vw_GetCensus_PhoneCallAllData>, Ivw_GetCensus_PhoneCallAllDataRepository
{
 public vw_GetCensus_PhoneCallAllDataRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
