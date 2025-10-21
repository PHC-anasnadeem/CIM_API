using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblFiles_From_JobRepository : BaseRepository<tblFiles_From_Job>, ItblFiles_From_JobRepository
{
 public tblFiles_From_JobRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
