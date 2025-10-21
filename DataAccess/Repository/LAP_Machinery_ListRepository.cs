using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class LAP_Machinery_ListRepository : BaseRepository<LAP_Machinery_List>, ILAP_Machinery_ListRepository
{
 public LAP_Machinery_ListRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
