using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobileUser_DistrictRepository : BaseRepository<tblMobileUser_District>, ItblMobileUser_DistrictRepository
{
 public tblMobileUser_DistrictRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
