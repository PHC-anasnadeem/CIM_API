using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblNewsSubCategoryRepository : BaseRepository<tblNewsSubCategory>, ItblNewsSubCategoryRepository
{
 public tblNewsSubCategoryRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
