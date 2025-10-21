using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetCensusAllData_BKP_18May2022Repository : BaseRepository<vw_GetCensusAllData_BKP_18May2022>, Ivw_GetCensusAllData_BKP_18May2022Repository
{
 public vw_GetCensusAllData_BKP_18May2022Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
