using System.Collections.Generic;
using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
using Microsoft.Data.SqlClient;
using System.Collections;
using Service.Contracts;
using System.Data;
using System.Linq.Expressions;
using System.Linq;
using System;
namespace Service.Services
{
public class vw_GetCensus_PHC_Data_MobileService : Ivw_GetCensus_PHC_Data_MobileService
{
private readonly Ivw_GetCensus_PHC_Data_MobileRepository _vw_GetCensus_PHC_Data_MobileRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetCensus_PHC_Data_MobileService(Ivw_GetCensus_PHC_Data_MobileRepository objvw_GetCensus_PHC_Data_MobileRepository, IUnitofWork unitOfWork)
{
 _vw_GetCensus_PHC_Data_MobileRepository = objvw_GetCensus_PHC_Data_MobileRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetCensus_PHC_Data_MobileService Members
public IEnumerable<vw_GetCensus_PHC_Data_Mobile> Getvw_GetCensus_PHC_Data_Mobiles()
{
 return _vw_GetCensus_PHC_Data_MobileRepository.GetAll();
}
public IQueryable<vw_GetCensus_PHC_Data_Mobile> Getvw_GetCensus_PHC_Data_Mobiles(Expression<Func<vw_GetCensus_PHC_Data_Mobile, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetCensus_PHC_Data_MobileRepository.GetMany(where);
}
public vw_GetCensus_PHC_Data_Mobile Getvw_GetCensus_PHC_Data_MobileById(int id)
{
 return _vw_GetCensus_PHC_Data_MobileRepository.GetById(id);
}
public void Insertvw_GetCensus_PHC_Data_Mobile(vw_GetCensus_PHC_Data_Mobile objvw_GetCensus_PHC_Data_Mobile)
{
_vw_GetCensus_PHC_Data_MobileRepository.Add(objvw_GetCensus_PHC_Data_Mobile);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetCensus_PHC_Data_Mobile(IEnumerable<vw_GetCensus_PHC_Data_Mobile> objvw_GetCensus_PHC_Data_Mobile)
{
foreach (var item in objvw_GetCensus_PHC_Data_Mobile)
{
 _vw_GetCensus_PHC_Data_MobileRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetCensus_PHC_Data_Mobile(vw_GetCensus_PHC_Data_Mobile objvw_GetCensus_PHC_Data_Mobile)
{
   _vw_GetCensus_PHC_Data_MobileRepository.Update(objvw_GetCensus_PHC_Data_Mobile);
   _unitOfWork.Commit();
 }
public void Deletevw_GetCensus_PHC_Data_Mobile(vw_GetCensus_PHC_Data_Mobile objvw_GetCensus_PHC_Data_Mobile)
{
    _vw_GetCensus_PHC_Data_MobileRepository.Delete(objvw_GetCensus_PHC_Data_Mobile);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetCensus_PHC_Data_MobileRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetCensus_PHC_Data_MobileRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetCensus_PHC_Data_MobileRepository != null)
       {
           _vw_GetCensus_PHC_Data_MobileRepository.Dispose();
       }
       if (_unitOfWork != null)
       {
           _unitOfWork.Dispose();
       }
   }
 }
 public void Dispose()
 {
     Dispose(true);
    GC.SuppressFinalize(this);
}
 ~vw_GetCensus_PHC_Data_MobileService()
 {
     Dispose();
 }
}
}
