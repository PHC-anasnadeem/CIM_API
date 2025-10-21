using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblLicenseFeeRepository : BaseRepository<tblLicenseFee>, ItblLicenseFeeRepository
{
 public tblLicenseFeeRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
