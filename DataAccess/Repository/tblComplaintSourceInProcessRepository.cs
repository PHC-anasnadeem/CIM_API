using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblComplaintSourceInProcessRepository : BaseRepository<tblComplaintSourceInProcess>, ItblComplaintSourceInProcessRepository
{
 public tblComplaintSourceInProcessRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
