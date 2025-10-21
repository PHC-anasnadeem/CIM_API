using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblDespatchRepository : BaseRepository<tblDespatch>, ItblDespatchRepository
{
 public tblDespatchRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
