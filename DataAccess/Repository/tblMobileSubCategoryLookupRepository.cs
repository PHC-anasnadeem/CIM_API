using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobileSubCategoryLookupRepository : BaseRepository<tblMobileSubCategoryLookup>, ItblMobileSubCategoryLookupRepository
{
 public tblMobileSubCategoryLookupRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
