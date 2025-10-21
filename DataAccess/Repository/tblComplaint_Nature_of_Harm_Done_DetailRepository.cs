using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblComplaint_Nature_of_Harm_Done_DetailRepository : BaseRepository<tblComplaint_Nature_of_Harm_Done_Detail>, ItblComplaint_Nature_of_Harm_Done_DetailRepository
{
 public tblComplaint_Nature_of_Harm_Done_DetailRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
