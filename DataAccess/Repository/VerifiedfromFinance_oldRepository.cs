using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class VerifiedfromFinance_oldRepository : BaseRepository<VerifiedfromFinance_old>, IVerifiedfromFinance_oldRepository
{
 public VerifiedfromFinance_oldRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
