using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblCollection_TypeRepository : BaseRepository<tblCollection_Type>, ItblCollection_TypeRepository
{
 public tblCollection_TypeRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
