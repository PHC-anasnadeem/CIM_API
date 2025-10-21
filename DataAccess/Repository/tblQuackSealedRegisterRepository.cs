using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblQuackSealedRegisterRepository : BaseRepository<tblQuackSealedRegister>, ItblQuackSealedRegisterRepository
{
 public tblQuackSealedRegisterRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
