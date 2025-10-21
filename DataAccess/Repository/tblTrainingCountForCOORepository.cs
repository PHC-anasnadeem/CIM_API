using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblTrainingCountForCOORepository : BaseRepository<tblTrainingCountForCOO>, ItblTrainingCountForCOORepository
{
 public tblTrainingCountForCOORepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
