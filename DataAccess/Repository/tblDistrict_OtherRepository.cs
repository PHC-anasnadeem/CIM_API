using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblDistrict_OtherRepository : BaseRepository<tblDistrict_Other>, ItblDistrict_OtherRepository
{
 public tblDistrict_OtherRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
