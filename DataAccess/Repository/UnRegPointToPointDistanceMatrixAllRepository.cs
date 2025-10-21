using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class UnRegPointToPointDistanceMatrixAllRepository : BaseRepository<UnRegPointToPointDistanceMatrixAll>, IUnRegPointToPointDistanceMatrixAllRepository
{
 public UnRegPointToPointDistanceMatrixAllRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
