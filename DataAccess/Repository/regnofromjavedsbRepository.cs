using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class regnofromjavedsbRepository : BaseRepository<regnofromjavedsb>, IregnofromjavedsbRepository
{
 public regnofromjavedsbRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
