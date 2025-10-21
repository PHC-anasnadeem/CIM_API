using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMSDS_Document_DetailRepository : BaseRepository<tblMSDS_Document_Detail>, ItblMSDS_Document_DetailRepository
{
 public tblMSDS_Document_DetailRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
