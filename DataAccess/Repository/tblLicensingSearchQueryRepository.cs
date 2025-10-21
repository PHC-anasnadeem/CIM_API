using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblLicensingSearchQueryRepository : BaseRepository<tblLicensingSearchQuery>, ItblLicensingSearchQueryRepository
{
 public tblLicensingSearchQueryRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
