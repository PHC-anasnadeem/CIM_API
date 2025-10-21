using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHCE_CategoryRepository : BaseRepository<tblHCE_Category>, ItblHCE_CategoryRepository
{
 public tblHCE_CategoryRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
