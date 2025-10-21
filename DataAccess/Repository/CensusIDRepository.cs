using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class CensusIDRepository : BaseRepository<CensusID>, ICensusIDRepository
{
 public CensusIDRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
