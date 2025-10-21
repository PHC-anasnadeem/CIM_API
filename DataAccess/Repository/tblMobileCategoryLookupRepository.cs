using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobileCategoryLookupRepository : BaseRepository<tblMobileCategoryLookup>, ItblMobileCategoryLookupRepository
{
 public tblMobileCategoryLookupRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
