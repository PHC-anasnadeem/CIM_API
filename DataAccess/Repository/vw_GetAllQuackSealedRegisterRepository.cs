using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetAllQuackSealedRegisterRepository : BaseRepository<vw_GetAllQuackSealedRegister>, Ivw_GetAllQuackSealedRegisterRepository
{
 public vw_GetAllQuackSealedRegisterRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
