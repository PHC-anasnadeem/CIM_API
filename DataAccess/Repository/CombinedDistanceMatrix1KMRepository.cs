using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class CombinedDistanceMatrix1KMRepository : BaseRepository<CombinedDistanceMatrix1KM>, ICombinedDistanceMatrix1KMRepository
{
 public CombinedDistanceMatrix1KMRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
