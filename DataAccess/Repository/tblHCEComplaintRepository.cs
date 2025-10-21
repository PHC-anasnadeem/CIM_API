using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHCEComplaintRepository : BaseRepository<tblHCEComplaint>, ItblHCEComplaintRepository
{
 public tblHCEComplaintRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
