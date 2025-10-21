using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblCensusCompleteData_BKP_15APR2025Repository : BaseRepository<tblCensusCompleteData_BKP_15APR2025>, ItblCensusCompleteData_BKP_15APR2025Repository
{
 public tblCensusCompleteData_BKP_15APR2025Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
