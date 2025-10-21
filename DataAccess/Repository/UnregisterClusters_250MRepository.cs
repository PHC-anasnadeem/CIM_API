using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class UnregisterClusters_250MRepository : BaseRepository<UnregisterClusters_250M>, IUnregisterClusters_250MRepository
{
 public UnregisterClusters_250MRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
