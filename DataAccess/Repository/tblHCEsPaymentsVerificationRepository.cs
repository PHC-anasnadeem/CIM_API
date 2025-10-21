using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHCEsPaymentsVerificationRepository : BaseRepository<tblHCEsPaymentsVerification>, ItblHCEsPaymentsVerificationRepository
{
 public tblHCEsPaymentsVerificationRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
