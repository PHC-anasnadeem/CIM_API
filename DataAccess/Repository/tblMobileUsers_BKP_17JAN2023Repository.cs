using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobileUsers_BKP_17JAN2023Repository : BaseRepository<tblMobileUsers_BKP_17JAN2023>, ItblMobileUsers_BKP_17JAN2023Repository
{
 public tblMobileUsers_BKP_17JAN2023Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
