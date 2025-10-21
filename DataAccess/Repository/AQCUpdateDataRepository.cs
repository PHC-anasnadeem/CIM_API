using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class AQCUpdateDataRepository : BaseRepository<AQCUpdateData>, IAQCUpdateDataRepository
{
 public AQCUpdateDataRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
