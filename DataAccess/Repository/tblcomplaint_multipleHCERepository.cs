using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblcomplaint_multipleHCERepository : BaseRepository<tblcomplaint_multipleHCE>, Itblcomplaint_multipleHCERepository
{
 public tblcomplaint_multipleHCERepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
