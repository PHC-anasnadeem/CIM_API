using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblComplaintRecommendationRepository : BaseRepository<tblComplaintRecommendation>, ItblComplaintRecommendationRepository
{
 public tblComplaintRecommendationRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
