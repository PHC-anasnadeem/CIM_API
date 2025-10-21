using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblFollowUpRepository : BaseRepository<tblFollowUp>, ItblFollowUpRepository
{
 public tblFollowUpRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
