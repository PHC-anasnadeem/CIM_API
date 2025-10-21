using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblComplaintRepository : BaseRepository<tblComplaint>, ItblComplaintRepository
{
 public tblComplaintRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
