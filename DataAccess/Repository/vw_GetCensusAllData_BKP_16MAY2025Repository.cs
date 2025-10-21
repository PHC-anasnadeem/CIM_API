using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetCensusAllData_BKP_16MAY2025Repository : BaseRepository<vw_GetCensusAllData_BKP_16MAY2025>, Ivw_GetCensusAllData_BKP_16MAY2025Repository
{
 public vw_GetCensusAllData_BKP_16MAY2025Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
