using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblNewsDocArchiveMaster_TransRepository : BaseRepository<tblNewsDocArchiveMaster_Trans>, ItblNewsDocArchiveMaster_TransRepository
{
 public tblNewsDocArchiveMaster_TransRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
