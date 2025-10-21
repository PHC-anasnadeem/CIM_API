using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblRequestForReg_DeReg_From_PHC_ProdRepository : BaseRepository<tblRequestForReg_DeReg_From_PHC_Prod>, ItblRequestForReg_DeReg_From_PHC_ProdRepository
{
 public tblRequestForReg_DeReg_From_PHC_ProdRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
