using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblLitigation_Counsel_DetailRepository : BaseRepository<tblLitigation_Counsel_Detail>, ItblLitigation_Counsel_DetailRepository
{
 public tblLitigation_Counsel_DetailRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
