using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class CombinedDistanceMatrixUnregistered250MRepository : BaseRepository<CombinedDistanceMatrixUnregistered250M>, ICombinedDistanceMatrixUnregistered250MRepository
{
 public CombinedDistanceMatrixUnregistered250MRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
