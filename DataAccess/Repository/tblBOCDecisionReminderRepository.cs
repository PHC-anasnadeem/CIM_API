using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblBOCDecisionReminderRepository : BaseRepository<tblBOCDecisionReminder>, ItblBOCDecisionReminderRepository
{
 public tblBOCDecisionReminderRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
