using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class CombinedDistanceMatrixRepository : BaseRepository<CombinedDistanceMatrix>, ICombinedDistanceMatrixRepository
{
 public CombinedDistanceMatrixRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
