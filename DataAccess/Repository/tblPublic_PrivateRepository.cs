using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblPublic_PrivateRepository : BaseRepository<tblPublic_Private>, ItblPublic_PrivateRepository
{
 public tblPublic_PrivateRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
