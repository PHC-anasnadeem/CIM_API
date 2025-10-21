using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblComplaint_unRegisteredRepository : BaseRepository<tblComplaint_unRegistered>, ItblComplaint_unRegisteredRepository
{
 public tblComplaint_unRegisteredRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
