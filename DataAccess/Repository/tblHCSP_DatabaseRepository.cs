using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHCSP_DatabaseRepository : BaseRepository<tblHCSP_Database>, ItblHCSP_DatabaseRepository
{
 public tblHCSP_DatabaseRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
