using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblComplaint_Mode_SourceRepository : BaseRepository<tblComplaint_Mode_Source>, ItblComplaint_Mode_SourceRepository
{
 public tblComplaint_Mode_SourceRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
