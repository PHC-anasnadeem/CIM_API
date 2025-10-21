using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobileUser_District_TESTRepository : BaseRepository<tblMobileUser_District_TEST>, ItblMobileUser_District_TESTRepository
{
 public tblMobileUser_District_TESTRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
