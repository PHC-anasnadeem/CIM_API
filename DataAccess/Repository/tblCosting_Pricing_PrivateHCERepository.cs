using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblCosting_Pricing_PrivateHCERepository : BaseRepository<tblCosting_Pricing_PrivateHCE>, ItblCosting_Pricing_PrivateHCERepository
{
 public tblCosting_Pricing_PrivateHCERepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
