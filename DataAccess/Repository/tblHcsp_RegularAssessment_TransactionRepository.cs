using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHcsp_RegularAssessment_TransactionRepository : BaseRepository<tblHcsp_RegularAssessment_Transaction>, ItblHcsp_RegularAssessment_TransactionRepository
{
 public tblHcsp_RegularAssessment_TransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
