using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblComplaintLossRepository : BaseRepository<tblComplaintLoss>, ItblComplaintLossRepository
{
 public tblComplaintLossRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
