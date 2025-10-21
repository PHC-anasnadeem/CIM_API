using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblStatusOfComplaintRepository : BaseRepository<tblStatusOfComplaint>, ItblStatusOfComplaintRepository
{
 public tblStatusOfComplaintRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
