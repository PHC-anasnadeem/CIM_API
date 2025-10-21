using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblCensusCompleteData_BKP_24Nov2021Repository : BaseRepository<tblCensusCompleteData_BKP_24Nov2021>, ItblCensusCompleteData_BKP_24Nov2021Repository
{
 public tblCensusCompleteData_BKP_24Nov2021Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
