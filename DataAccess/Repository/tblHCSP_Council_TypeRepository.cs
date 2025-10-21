using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHCSP_Council_TypeRepository : BaseRepository<tblHCSP_Council_Type>, ItblHCSP_Council_TypeRepository
{
 public tblHCSP_Council_TypeRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
