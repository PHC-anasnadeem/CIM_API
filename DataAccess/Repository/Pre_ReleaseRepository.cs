using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class Pre_ReleaseRepository : BaseRepository<Pre_Release>, IPre_ReleaseRepository
{
 public Pre_ReleaseRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
