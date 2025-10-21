using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblPhcLicenseType_SubTypeRepository : BaseRepository<tblPhcLicenseType_SubType>, ItblPhcLicenseType_SubTypeRepository
{
 public tblPhcLicenseType_SubTypeRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
