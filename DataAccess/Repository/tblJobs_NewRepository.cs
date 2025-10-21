using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblJobs_NewRepository : BaseRepository<tblJobs_New>, ItblJobs_NewRepository
{
 public tblJobs_NewRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
