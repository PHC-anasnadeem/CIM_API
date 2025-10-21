using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblHcsp_PreAssessment_TransactionRepository : BaseRepository<tblHcsp_PreAssessment_Transaction>, ItblHcsp_PreAssessment_TransactionRepository
{
 public tblHcsp_PreAssessment_TransactionRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
