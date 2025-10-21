using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobileUsers_LogRepository : BaseRepository<tblMobileUsers_Log>, ItblMobileUsers_LogRepository
{
 public tblMobileUsers_LogRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
