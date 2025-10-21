using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblNewsCategoryRepository : BaseRepository<tblNewsCategory>, ItblNewsCategoryRepository
{
 public tblNewsCategoryRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
