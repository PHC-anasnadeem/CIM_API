using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class ErrorRepository : BaseRepository<Error>, IErrorRepository
{
 public ErrorRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
