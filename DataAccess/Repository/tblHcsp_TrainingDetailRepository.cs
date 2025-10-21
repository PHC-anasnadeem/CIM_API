using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHcsp_TrainingDetailRepository : BaseRepository<tblHcsp_TrainingDetail>, ItblHcsp_TrainingDetailRepository
{
 public tblHcsp_TrainingDetailRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
