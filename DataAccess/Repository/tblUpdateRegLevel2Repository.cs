using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblUpdateRegLevel2Repository : BaseRepository<tblUpdateRegLevel2>, ItblUpdateRegLevel2Repository
{
 public tblUpdateRegLevel2Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
