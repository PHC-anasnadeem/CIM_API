using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblTraineeTypeRepository : BaseRepository<tblTraineeType>, ItblTraineeTypeRepository
{
 public tblTraineeTypeRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
