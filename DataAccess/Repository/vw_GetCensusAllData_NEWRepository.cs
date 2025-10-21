using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetCensusAllData_NEWRepository : BaseRepository<vw_GetCensusAllData_NEW>, Ivw_GetCensusAllData_NEWRepository
{
 public vw_GetCensusAllData_NEWRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
