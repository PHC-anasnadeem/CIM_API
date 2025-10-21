using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblReg_MachineryListRepository : BaseRepository<tblReg_MachineryList>, ItblReg_MachineryListRepository
{
 public tblReg_MachineryListRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
