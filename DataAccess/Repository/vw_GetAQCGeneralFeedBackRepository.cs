using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetAQCGeneralFeedBackRepository : BaseRepository<vw_GetAQCGeneralFeedBack>, Ivw_GetAQCGeneralFeedBackRepository
{
 public vw_GetAQCGeneralFeedBackRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
