using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblFieldWorkerRepository : BaseRepository<tblFieldWorker>, ItblFieldWorkerRepository
{
 public tblFieldWorkerRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
