using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
namespace DataAccess.Repository
{
public class PhcRegistration_EquipmentRepository : BaseRepository<PhcRegistration_Equipment>, IPhcRegistration_EquipmentRepository
{
 public PhcRegistration_EquipmentRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
