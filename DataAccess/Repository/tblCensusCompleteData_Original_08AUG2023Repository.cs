using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblCensusCompleteData_Original_08AUG2023Repository : BaseRepository<tblCensusCompleteData_Original_08AUG2023>, ItblCensusCompleteData_Original_08AUG2023Repository
{
 public tblCensusCompleteData_Original_08AUG2023Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
