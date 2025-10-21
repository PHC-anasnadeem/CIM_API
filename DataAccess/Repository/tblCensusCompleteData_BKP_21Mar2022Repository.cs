using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblCensusCompleteData_BKP_21Mar2022Repository : BaseRepository<tblCensusCompleteData_BKP_21Mar2022>, ItblCensusCompleteData_BKP_21Mar2022Repository
{
 public tblCensusCompleteData_BKP_21Mar2022Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
