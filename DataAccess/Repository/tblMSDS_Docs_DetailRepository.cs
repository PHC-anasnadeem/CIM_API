using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMSDS_Docs_DetailRepository : BaseRepository<tblMSDS_Docs_Detail>, ItblMSDS_Docs_DetailRepository
{
 public tblMSDS_Docs_DetailRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
