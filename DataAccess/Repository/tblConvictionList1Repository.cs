using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblConvictionList1Repository : BaseRepository<tblConvictionList1>, ItblConvictionList1Repository
{
 public tblConvictionList1Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
