using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblJobApplicantEducationRepository : BaseRepository<tblJobApplicantEducation>, ItblJobApplicantEducationRepository
{
 public tblJobApplicantEducationRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
