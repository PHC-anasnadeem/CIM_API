using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobileQuackCategoryRepository : BaseRepository<tblMobileQuackCategory>, ItblMobileQuackCategoryRepository
{
 public tblMobileQuackCategoryRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
