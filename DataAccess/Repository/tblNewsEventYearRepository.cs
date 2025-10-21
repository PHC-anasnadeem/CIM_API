using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblNewsEventYearRepository : BaseRepository<tblNewsEventYear>, ItblNewsEventYearRepository
{
 public tblNewsEventYearRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
