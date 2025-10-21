using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblQuackeryNature_WebRepository : BaseRepository<tblQuackeryNature_Web>, ItblQuackeryNature_WebRepository
{
 public tblQuackeryNature_WebRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
