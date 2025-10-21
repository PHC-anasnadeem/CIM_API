using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class TEMP_PKIDRepository : BaseRepository<TEMP_PKID>, ITEMP_PKIDRepository
{
 public TEMP_PKIDRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
