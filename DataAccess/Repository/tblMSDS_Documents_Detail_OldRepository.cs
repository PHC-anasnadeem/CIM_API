using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMSDS_Documents_Detail_OldRepository : BaseRepository<tblMSDS_Documents_Detail_Old>, ItblMSDS_Documents_Detail_OldRepository
{
 public tblMSDS_Documents_Detail_OldRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
