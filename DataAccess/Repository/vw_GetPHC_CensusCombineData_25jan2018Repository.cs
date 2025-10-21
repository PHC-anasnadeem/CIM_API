using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class vw_GetPHC_CensusCombineData_25jan2018Repository : BaseRepository<vw_GetPHC_CensusCombineData_25jan2018>, Ivw_GetPHC_CensusCombineData_25jan2018Repository
{
 public vw_GetPHC_CensusCombineData_25jan2018Repository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
