using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetAllCensusDataRepository : BaseRepository<vw_GetAllCensusData>, Ivw_GetAllCensusDataRepository
{
 public vw_GetAllCensusDataRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
