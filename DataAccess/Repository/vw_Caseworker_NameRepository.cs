using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_Caseworker_NameRepository : BaseRepository<vw_Caseworker_Name>, Ivw_Caseworker_NameRepository
{
 public vw_Caseworker_NameRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
