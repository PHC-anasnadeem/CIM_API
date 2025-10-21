using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblCG_Verified_Code_ListRepository : BaseRepository<tblCG_Verified_Code_List>, ItblCG_Verified_Code_ListRepository
{
 public tblCG_Verified_Code_ListRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
