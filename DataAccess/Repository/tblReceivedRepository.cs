using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblReceivedRepository : BaseRepository<tblReceived>, ItblReceivedRepository
{
 public tblReceivedRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
