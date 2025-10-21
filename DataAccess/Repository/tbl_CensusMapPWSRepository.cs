using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tbl_CensusMapPWSRepository : BaseRepository<tbl_CensusMapPWS>, Itbl_CensusMapPWSRepository
{
 public tbl_CensusMapPWSRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
