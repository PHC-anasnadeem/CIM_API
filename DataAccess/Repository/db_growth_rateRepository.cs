using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class db_growth_rateRepository : BaseRepository<db_growth_rate>, Idb_growth_rateRepository
{
 public db_growth_rateRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
