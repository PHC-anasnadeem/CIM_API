using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class aaaaaRepository : BaseRepository<aaaaa>, IaaaaaRepository
{
 public aaaaaRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
