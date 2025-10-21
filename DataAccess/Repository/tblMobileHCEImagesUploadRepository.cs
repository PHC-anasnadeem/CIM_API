using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblMobileHCEImagesUploadRepository : BaseRepository<tblMobileHCEImagesUpload>, ItblMobileHCEImagesUploadRepository
{
 public tblMobileHCEImagesUploadRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
