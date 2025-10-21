using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetCensusAllDataRepository : BaseRepository<vw_GetCensusAllData>, Ivw_GetCensusAllDataRepository
{
 public vw_GetCensusAllDataRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
