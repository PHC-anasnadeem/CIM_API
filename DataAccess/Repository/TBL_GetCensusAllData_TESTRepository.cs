using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class TBL_GetCensusAllData_TESTRepository : BaseRepository<TBL_GetCensusAllData_TEST>, ITBL_GetCensusAllData_TESTRepository
{
 public TBL_GetCensusAllData_TESTRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
