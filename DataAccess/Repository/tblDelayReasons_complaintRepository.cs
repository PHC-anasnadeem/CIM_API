using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblDelayReasons_complaintRepository : BaseRepository<tblDelayReasons_complaint>, ItblDelayReasons_complaintRepository
{
 public tblDelayReasons_complaintRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
