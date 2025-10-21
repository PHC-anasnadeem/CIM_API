using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class LAP_HCE_ComplaintRepository : BaseRepository<LAP_HCE_Complaint>, ILAP_HCE_ComplaintRepository
{
 public LAP_HCE_ComplaintRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
