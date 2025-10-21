using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobileImages_BKP_30June2022Repository : BaseRepository<tblMobileImages_BKP_30June2022>, ItblMobileImages_BKP_30June2022Repository
{
 public tblMobileImages_BKP_30June2022Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
