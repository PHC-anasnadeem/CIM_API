using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblLegalInterimReliefRepository : BaseRepository<tblLegalInterimRelief>, ItblLegalInterimReliefRepository
{
 public tblLegalInterimReliefRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
