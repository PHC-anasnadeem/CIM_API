using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHceLoginRepository : BaseRepository<tblHceLogin>, ItblHceLoginRepository
{
 public tblHceLoginRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
