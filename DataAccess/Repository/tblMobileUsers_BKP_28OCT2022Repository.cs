using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobileUsers_BKP_28OCT2022Repository : BaseRepository<tblMobileUsers_BKP_28OCT2022>, ItblMobileUsers_BKP_28OCT2022Repository
{
 public tblMobileUsers_BKP_28OCT2022Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
