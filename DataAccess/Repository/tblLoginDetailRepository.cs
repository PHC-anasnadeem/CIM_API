using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblLoginDetailRepository : BaseRepository<tblLoginDetail>, ItblLoginDetailRepository
{
 public tblLoginDetailRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
