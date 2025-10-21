using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblNewsDocArchiveMasterRepository : BaseRepository<tblNewsDocArchiveMaster>, ItblNewsDocArchiveMasterRepository
{
 public tblNewsDocArchiveMasterRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
