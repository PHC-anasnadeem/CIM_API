using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblBOCReminderCommunicationMediaRepository : BaseRepository<tblBOCReminderCommunicationMedia>, ItblBOCReminderCommunicationMediaRepository
{
 public tblBOCReminderCommunicationMediaRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
