using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblPhoneCalls_WebRepository : BaseRepository<tblPhoneCalls_Web>, ItblPhoneCalls_WebRepository
{
 public tblPhoneCalls_WebRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
