using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblAQCGeneralFeedBack_HistoryRepository : BaseRepository<tblAQCGeneralFeedBack_History>, ItblAQCGeneralFeedBack_HistoryRepository
{
 public tblAQCGeneralFeedBack_HistoryRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
