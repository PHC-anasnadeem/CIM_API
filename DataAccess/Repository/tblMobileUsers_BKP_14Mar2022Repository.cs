using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobileUsers_BKP_14Mar2022Repository : BaseRepository<tblMobileUsers_BKP_14Mar2022>, ItblMobileUsers_BKP_14Mar2022Repository
{
 public tblMobileUsers_BKP_14Mar2022Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
