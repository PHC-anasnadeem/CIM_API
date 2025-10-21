using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblDEONameRepository : BaseRepository<tblDEOName>, ItblDEONameRepository
{
 public tblDEONameRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
