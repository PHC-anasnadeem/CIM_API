using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tbTHQ_DHQInfo_MedicalEquipmentRepository : BaseRepository<tbTHQ_DHQInfo_MedicalEquipment>, ItbTHQ_DHQInfo_MedicalEquipmentRepository
{
 public tbTHQ_DHQInfo_MedicalEquipmentRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
