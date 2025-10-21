using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetAllQuackSealedRegister_OtherCaseRepository : BaseRepository<vw_GetAllQuackSealedRegister_OtherCase>, Ivw_GetAllQuackSealedRegister_OtherCaseRepository
{
 public vw_GetAllQuackSealedRegister_OtherCaseRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
