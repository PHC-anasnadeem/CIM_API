using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobileRegStatuRepository : BaseRepository<tblMobileRegStatu>, ItblMobileRegStatuRepository
{
 public tblMobileRegStatuRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
