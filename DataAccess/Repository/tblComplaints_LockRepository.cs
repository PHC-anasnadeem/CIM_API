using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblComplaints_LockRepository : BaseRepository<tblComplaints_Lock>, ItblComplaints_LockRepository
{
 public tblComplaints_LockRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
