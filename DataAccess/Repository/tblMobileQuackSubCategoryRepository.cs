using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobileQuackSubCategoryRepository : BaseRepository<tblMobileQuackSubCategory>, ItblMobileQuackSubCategoryRepository
{
 public tblMobileQuackSubCategoryRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
