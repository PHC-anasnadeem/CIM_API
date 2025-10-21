using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMenuRepository : BaseRepository<tblMenu>, ItblMenuRepository
{
 public tblMenuRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
