using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblTehsilRepository : BaseRepository<tblTehsil>, ItblTehsilRepository
{
 public tblTehsilRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
