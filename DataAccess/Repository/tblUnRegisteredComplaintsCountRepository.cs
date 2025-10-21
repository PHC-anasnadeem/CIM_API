using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblUnRegisteredComplaintsCountRepository : BaseRepository<tblUnRegisteredComplaintsCount>, ItblUnRegisteredComplaintsCountRepository
{
 public tblUnRegisteredComplaintsCountRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
