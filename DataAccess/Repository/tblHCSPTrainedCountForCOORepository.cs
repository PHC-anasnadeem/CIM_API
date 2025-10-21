using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHCSPTrainedCountForCOORepository : BaseRepository<tblHCSPTrainedCountForCOO>, ItblHCSPTrainedCountForCOORepository
{
 public tblHCSPTrainedCountForCOORepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
