using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_LicensingFieldVisitsRepository : BaseRepository<vw_LicensingFieldVisits>, Ivw_LicensingFieldVisitsRepository
{
 public vw_LicensingFieldVisitsRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
