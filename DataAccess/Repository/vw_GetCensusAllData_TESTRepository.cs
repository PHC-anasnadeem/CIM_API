using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetCensusAllData_TESTRepository : BaseRepository<vw_GetCensusAllData_TEST>, Ivw_GetCensusAllData_TESTRepository
{
 public vw_GetCensusAllData_TESTRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
