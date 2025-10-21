using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetAllQuackSealedRegisteredRepository : BaseRepository<vw_GetAllQuackSealedRegistered>, Ivw_GetAllQuackSealedRegisteredRepository
{
 public vw_GetAllQuackSealedRegisteredRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
