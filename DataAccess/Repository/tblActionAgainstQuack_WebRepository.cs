using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblActionAgainstQuack_WebRepository : BaseRepository<tblActionAgainstQuack_Web>, ItblActionAgainstQuack_WebRepository
{
 public tblActionAgainstQuack_WebRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
