using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tblReg_MedicalEquipmentRepository : BaseRepository<tblReg_MedicalEquipment>, ItblReg_MedicalEquipmentRepository
{
 public tblReg_MedicalEquipmentRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
