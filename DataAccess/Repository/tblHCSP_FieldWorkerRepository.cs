using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHCSP_FieldWorkerRepository : BaseRepository<tblHCSP_FieldWorker>, ItblHCSP_FieldWorkerRepository
{
 public tblHCSP_FieldWorkerRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
