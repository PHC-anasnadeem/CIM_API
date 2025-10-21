using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblCensusData_2024Repository : BaseRepository<tblCensusData_2024>, ItblCensusData_2024Repository
{
 public tblCensusData_2024Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
