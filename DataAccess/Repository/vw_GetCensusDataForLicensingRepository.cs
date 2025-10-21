using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetCensusDataForLicensingRepository : BaseRepository<vw_GetCensusDataForLicensing>, Ivw_GetCensusDataForLicensingRepository
{
 public vw_GetCensusDataForLicensingRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
