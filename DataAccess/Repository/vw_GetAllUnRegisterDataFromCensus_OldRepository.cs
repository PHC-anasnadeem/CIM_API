using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetAllUnRegisterDataFromCensus_OldRepository : BaseRepository<vw_GetAllUnRegisterDataFromCensus_Old>, Ivw_GetAllUnRegisterDataFromCensus_OldRepository
{
 public vw_GetAllUnRegisterDataFromCensus_OldRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
