using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class tbTHQ_DHQInfo_NonMedicalEquipmentRepository : BaseRepository<tbTHQ_DHQInfo_NonMedicalEquipment>, ItbTHQ_DHQInfo_NonMedicalEquipmentRepository
{
 public tbTHQ_DHQInfo_NonMedicalEquipmentRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
