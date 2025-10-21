using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMSDS_Downloaded_Documents_DetailRepository : BaseRepository<tblMSDS_Downloaded_Documents_Detail>, ItblMSDS_Downloaded_Documents_DetailRepository
{
 public tblMSDS_Downloaded_Documents_DetailRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
