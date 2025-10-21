using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblLoginInfoRepository : BaseRepository<tblLoginInfo>, ItblLoginInfoRepository
{
 public tblLoginInfoRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
