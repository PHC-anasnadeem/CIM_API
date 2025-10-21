using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblCaseLitigationEmailRepository : BaseRepository<tblCaseLitigationEmail>, ItblCaseLitigationEmailRepository
{
 public tblCaseLitigationEmailRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
