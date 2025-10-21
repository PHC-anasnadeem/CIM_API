using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblCallCategoryRepository : BaseRepository<tblCallCategory>, ItblCallCategoryRepository
{
 public tblCallCategoryRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
