using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblConfigurationRepository : BaseRepository<tblConfiguration>, ItblConfigurationRepository
{
 public tblConfigurationRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
