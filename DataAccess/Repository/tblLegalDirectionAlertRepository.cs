using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblLegalDirectionAlertRepository : BaseRepository<tblLegalDirectionAlert>, ItblLegalDirectionAlertRepository
{
 public tblLegalDirectionAlertRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
