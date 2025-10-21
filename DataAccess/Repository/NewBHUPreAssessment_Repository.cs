using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class NewBHUPreAssessment_Repository : BaseRepository<NewBHUPreAssessment_>, INewBHUPreAssessment_Repository
{
 public NewBHUPreAssessment_Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
