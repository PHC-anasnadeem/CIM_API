using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class Public_PrivateRepository : BaseRepository<Public_Private>, IPublic_PrivateRepository
{
 public Public_PrivateRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
