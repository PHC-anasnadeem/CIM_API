using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetAllDistrictGovtFieldOfficersRepository : BaseRepository<vw_GetAllDistrictGovtFieldOfficers>, Ivw_GetAllDistrictGovtFieldOfficersRepository
{
 public vw_GetAllDistrictGovtFieldOfficersRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
