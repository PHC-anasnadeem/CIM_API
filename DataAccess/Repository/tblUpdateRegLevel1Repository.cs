using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblUpdateRegLevel1Repository : BaseRepository<tblUpdateRegLevel1>, ItblUpdateRegLevel1Repository
{
 public tblUpdateRegLevel1Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
