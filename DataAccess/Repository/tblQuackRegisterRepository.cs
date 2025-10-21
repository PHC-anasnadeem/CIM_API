using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblQuackRegisterRepository : BaseRepository<tblQuackRegister>, ItblQuackRegisterRepository
{
 public tblQuackRegisterRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
