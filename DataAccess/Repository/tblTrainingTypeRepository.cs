using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblTrainingTypeRepository : BaseRepository<tblTrainingType>, ItblTrainingTypeRepository
{
 public tblTrainingTypeRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
