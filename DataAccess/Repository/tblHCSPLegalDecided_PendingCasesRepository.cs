using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHCSPLegalDecided_PendingCasesRepository : BaseRepository<tblHCSPLegalDecided_PendingCases>, ItblHCSPLegalDecided_PendingCasesRepository
{
 public tblHCSPLegalDecided_PendingCasesRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
