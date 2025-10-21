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
public class LAP_Staff_Summery_DataService : ILAP_Staff_Summery_DataService
{
private readonly ILAP_Staff_Summery_DataRepository _LAP_Staff_Summery_DataRepository;
private readonly IUnitofWork _unitOfWork;
public LAP_Staff_Summery_DataService(ILAP_Staff_Summery_DataRepository objLAP_Staff_Summery_DataRepository, IUnitofWork unitOfWork)
{
 _LAP_Staff_Summery_DataRepository = objLAP_Staff_Summery_DataRepository;
 _unitOfWork = unitOfWork;
}
#region ILAP_Staff_Summery_DataService Members
public IEnumerable<LAP_Staff_Summery_Data> GetLAP_Staff_Summery_Datas()
{
 return _LAP_Staff_Summery_DataRepository.GetAll();
}
public IQueryable<LAP_Staff_Summery_Data> GetLAP_Staff_Summery_Datas(Expression<Func<LAP_Staff_Summery_Data, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _LAP_Staff_Summery_DataRepository.GetMany(where);
}
public LAP_Staff_Summery_Data GetLAP_Staff_Summery_DataById(int id)
{
 return _LAP_Staff_Summery_DataRepository.GetById(id);
}
public void InsertLAP_Staff_Summery_Data(LAP_Staff_Summery_Data objLAP_Staff_Summery_Data)
{
_LAP_Staff_Summery_DataRepository.Add(objLAP_Staff_Summery_Data);
_unitOfWork.Commit();
}
public void InsertBulkLAP_Staff_Summery_Data(IEnumerable<LAP_Staff_Summery_Data> objLAP_Staff_Summery_Data)
{
foreach (var item in objLAP_Staff_Summery_Data)
{
 _LAP_Staff_Summery_DataRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateLAP_Staff_Summery_Data(LAP_Staff_Summery_Data objLAP_Staff_Summery_Data)
{
   _LAP_Staff_Summery_DataRepository.Update(objLAP_Staff_Summery_Data);
   _unitOfWork.Commit();
 }
public void DeleteLAP_Staff_Summery_Data(LAP_Staff_Summery_Data objLAP_Staff_Summery_Data)
{
    _LAP_Staff_Summery_DataRepository.Delete(objLAP_Staff_Summery_Data);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _LAP_Staff_Summery_DataRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _LAP_Staff_Summery_DataRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_LAP_Staff_Summery_DataRepository != null)
       {
           _LAP_Staff_Summery_DataRepository.Dispose();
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
 ~LAP_Staff_Summery_DataService()
 {
     Dispose();
 }
}
}
