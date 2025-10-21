using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetCensusQuacksRepository : BaseRepository<vw_GetCensusQuacks>, Ivw_GetCensusQuacksRepository
{
 public vw_GetCensusQuacksRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
