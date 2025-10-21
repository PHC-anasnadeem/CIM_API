using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblComplaint_Nature_of_Harm_DoneRepository : BaseRepository<tblComplaint_Nature_of_Harm_Done>, ItblComplaint_Nature_of_Harm_DoneRepository
{
 public tblComplaint_Nature_of_Harm_DoneRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
