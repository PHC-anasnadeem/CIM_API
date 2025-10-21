using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblLegalCaseDisposalMethodRepository : BaseRepository<tblLegalCaseDisposalMethod>, ItblLegalCaseDisposalMethodRepository
{
 public tblLegalCaseDisposalMethodRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
