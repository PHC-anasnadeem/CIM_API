using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblReg_ServicesListRepository : BaseRepository<tblReg_ServicesList>, ItblReg_ServicesListRepository
{
 public tblReg_ServicesListRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
