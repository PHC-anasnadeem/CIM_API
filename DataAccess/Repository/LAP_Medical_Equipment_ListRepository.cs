using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class LAP_Medical_Equipment_ListRepository : BaseRepository<LAP_Medical_Equipment_List>, ILAP_Medical_Equipment_ListRepository
{
 public LAP_Medical_Equipment_ListRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
