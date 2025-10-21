using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHCSP_TypeRepository : BaseRepository<tblHCSP_Type>, ItblHCSP_TypeRepository
{
 public tblHCSP_TypeRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
