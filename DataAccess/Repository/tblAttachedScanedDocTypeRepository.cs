using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblAttachedScanedDocTypeRepository : BaseRepository<tblAttachedScanedDocType>, ItblAttachedScanedDocTypeRepository
{
 public tblAttachedScanedDocTypeRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
