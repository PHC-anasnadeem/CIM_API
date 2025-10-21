using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class LAP_Services_ListRepository : BaseRepository<LAP_Services_List>, ILAP_Services_ListRepository
{
 public LAP_Services_ListRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
