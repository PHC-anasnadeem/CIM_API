using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblJobApplicantTrainingRepository : BaseRepository<tblJobApplicantTraining>, ItblJobApplicantTrainingRepository
{
 public tblJobApplicantTrainingRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
