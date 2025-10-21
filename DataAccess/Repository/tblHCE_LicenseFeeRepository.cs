using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHCE_LicenseFeeRepository : BaseRepository<tblHCE_LicenseFee>, ItblHCE_LicenseFeeRepository
{
 public tblHCE_LicenseFeeRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
