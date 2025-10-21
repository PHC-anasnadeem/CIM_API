using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblActionAgainstQuack_Web_TransRepository : BaseRepository<tblActionAgainstQuack_Web_Trans>, ItblActionAgainstQuack_Web_TransRepository
{
 public tblActionAgainstQuack_Web_TransRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
