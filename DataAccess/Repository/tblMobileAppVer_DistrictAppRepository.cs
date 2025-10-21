using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobileAppVer_DistrictAppRepository : BaseRepository<tblMobileAppVer_DistrictApp>, ItblMobileAppVer_DistrictAppRepository
{
 public tblMobileAppVer_DistrictAppRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
