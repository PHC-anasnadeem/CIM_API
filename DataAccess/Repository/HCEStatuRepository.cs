using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class HCEStatuRepository : BaseRepository<HCEStatu>, IHCEStatuRepository
{
 public HCEStatuRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
