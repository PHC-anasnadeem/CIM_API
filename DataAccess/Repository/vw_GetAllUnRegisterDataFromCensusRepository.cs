using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetAllUnRegisterDataFromCensusRepository : BaseRepository<vw_GetAllUnRegisterDataFromCensus>, Ivw_GetAllUnRegisterDataFromCensusRepository
{
 public vw_GetAllUnRegisterDataFromCensusRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
