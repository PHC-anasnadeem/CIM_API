using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblJobApplicantExperienceRepository : BaseRepository<tblJobApplicantExperience>, ItblJobApplicantExperienceRepository
{
 public tblJobApplicantExperienceRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
