using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblTHQ_DHQUtilityRepository : BaseRepository<tblTHQ_DHQUtility>, ItblTHQ_DHQUtilityRepository
{
 public tblTHQ_DHQUtilityRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
