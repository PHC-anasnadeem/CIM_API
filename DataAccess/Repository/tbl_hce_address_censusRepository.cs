using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tbl_hce_address_censusRepository : BaseRepository<tbl_hce_address_census>, Itbl_hce_address_censusRepository
{
 public tbl_hce_address_censusRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
