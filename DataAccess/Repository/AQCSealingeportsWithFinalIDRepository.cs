using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class AQCSealingeportsWithFinalIDRepository : BaseRepository<AQCSealingeportsWithFinalID>, IAQCSealingeportsWithFinalIDRepository
{
 public AQCSealingeportsWithFinalIDRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
