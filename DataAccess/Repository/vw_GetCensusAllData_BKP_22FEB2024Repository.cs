using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetCensusAllData_BKP_22FEB2024Repository : BaseRepository<vw_GetCensusAllData_BKP_22FEB2024>, Ivw_GetCensusAllData_BKP_22FEB2024Repository
{
 public vw_GetCensusAllData_BKP_22FEB2024Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
