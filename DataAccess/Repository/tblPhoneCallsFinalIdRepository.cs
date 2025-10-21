using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblPhoneCallsFinalIdRepository : BaseRepository<tblPhoneCallsFinalId>, ItblPhoneCallsFinalIdRepository
{
 public tblPhoneCallsFinalIdRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
