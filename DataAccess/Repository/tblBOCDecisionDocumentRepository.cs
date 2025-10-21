using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblBOCDecisionDocumentRepository : BaseRepository<tblBOCDecisionDocument>, ItblBOCDecisionDocumentRepository
{
 public tblBOCDecisionDocumentRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
