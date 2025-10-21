using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblLicensingAlertRepository : BaseRepository<tblLicensingAlert>, ItblLicensingAlertRepository
{
 public tblLicensingAlertRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
