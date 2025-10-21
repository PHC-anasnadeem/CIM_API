using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHCSP_TraineeContactNumbersRepository : BaseRepository<tblHCSP_TraineeContactNumbers>, ItblHCSP_TraineeContactNumbersRepository
{
 public tblHCSP_TraineeContactNumbersRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
