using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMessageRepository : BaseRepository<tblMessage>, ItblMessageRepository
{
 public tblMessageRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
