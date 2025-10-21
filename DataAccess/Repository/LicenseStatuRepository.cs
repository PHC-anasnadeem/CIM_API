using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class LicenseStatuRepository : BaseRepository<LicenseStatu>, ILicenseStatuRepository
{
 public LicenseStatuRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
