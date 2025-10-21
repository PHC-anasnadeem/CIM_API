using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblContactRepository : BaseRepository<tblContact>, ItblContactRepository
{
 public tblContactRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
