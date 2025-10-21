using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblStatus_LicensingRepository : BaseRepository<tblStatus_Licensing>, ItblStatus_LicensingRepository
{
 public tblStatus_LicensingRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
