using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class QuackClusters_1KMRepository : BaseRepository<QuackClusters_1KM>, IQuackClusters_1KMRepository
{
 public QuackClusters_1KMRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
