using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblBOCReminderToRepository : BaseRepository<tblBOCReminderTo>, ItblBOCReminderToRepository
{
 public tblBOCReminderToRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
