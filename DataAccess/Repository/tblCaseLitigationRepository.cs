using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblCaseLitigationRepository : BaseRepository<tblCaseLitigation>, ItblCaseLitigationRepository
{
 public tblCaseLitigationRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
