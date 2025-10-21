using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class db_growth_rate_detailRepository : BaseRepository<db_growth_rate_detail>, Idb_growth_rate_detailRepository
{
 public db_growth_rate_detailRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
