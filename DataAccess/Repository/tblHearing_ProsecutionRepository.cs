using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHearing_ProsecutionRepository : BaseRepository<tblHearing_Prosecution>, ItblHearing_ProsecutionRepository
{
 public tblHearing_ProsecutionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
