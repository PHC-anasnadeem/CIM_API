using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblOrg_Type_newschemeRepository : BaseRepository<tblOrg_Type_newscheme>, ItblOrg_Type_newschemeRepository
{
 public tblOrg_Type_newschemeRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
