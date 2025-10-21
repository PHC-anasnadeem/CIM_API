using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class LAP_tblLicenseFeeRepository : BaseRepository<LAP_tblLicenseFee>, ILAP_tblLicenseFeeRepository
{
 public LAP_tblLicenseFeeRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
