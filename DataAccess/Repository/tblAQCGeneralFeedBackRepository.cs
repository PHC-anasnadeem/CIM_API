using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblAQCGeneralFeedBackRepository : BaseRepository<tblAQCGeneralFeedBack>, ItblAQCGeneralFeedBackRepository
{
 public tblAQCGeneralFeedBackRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
