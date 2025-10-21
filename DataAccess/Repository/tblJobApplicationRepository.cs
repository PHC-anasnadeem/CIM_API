using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblJobApplicationRepository : BaseRepository<tblJobApplication>, ItblJobApplicationRepository
{
 public tblJobApplicationRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
