using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_complaints_basic_infoRepository : BaseRepository<vw_complaints_basic_info>, Ivw_complaints_basic_infoRepository
{
 public vw_complaints_basic_infoRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
