using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblDirectorateRepository : BaseRepository<tblDirectorate>, ItblDirectorateRepository
{
 public tblDirectorateRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
