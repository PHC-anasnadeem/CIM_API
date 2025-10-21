using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class Regional_OfficeRepository : BaseRepository<Regional_Office>, IRegional_OfficeRepository
{
 public Regional_OfficeRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
