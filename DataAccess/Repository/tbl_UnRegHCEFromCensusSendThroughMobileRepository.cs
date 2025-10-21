using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tbl_UnRegHCEFromCensusSendThroughMobileRepository : BaseRepository<tbl_UnRegHCEFromCensusSendThroughMobile>, Itbl_UnRegHCEFromCensusSendThroughMobileRepository
{
 public tbl_UnRegHCEFromCensusSendThroughMobileRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
