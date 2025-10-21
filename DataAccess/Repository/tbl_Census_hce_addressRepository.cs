using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tbl_Census_hce_addressRepository : BaseRepository<tbl_Census_hce_address>, Itbl_Census_hce_addressRepository
{
 public tbl_Census_hce_addressRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
