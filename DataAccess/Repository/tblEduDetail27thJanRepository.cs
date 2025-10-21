using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblEduDetail27thJanRepository : BaseRepository<tblEduDetail27thJan>, ItblEduDetail27thJanRepository
{
 public tblEduDetail27thJanRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
