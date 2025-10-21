using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblModuleRepository : BaseRepository<tblModule>, ItblModuleRepository
{
 public tblModuleRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
