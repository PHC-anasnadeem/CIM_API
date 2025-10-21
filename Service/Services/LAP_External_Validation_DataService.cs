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
public class LAP_External_Validation_DataService : ILAP_External_Validation_DataService
{
private readonly ILAP_External_Validation_DataRepository _LAP_External_Validation_DataRepository;
private readonly IUnitofWork _unitOfWork;
public LAP_External_Validation_DataService(ILAP_External_Validation_DataRepository objLAP_External_Validation_DataRepository, IUnitofWork unitOfWork)
{
 _LAP_External_Validation_DataRepository = objLAP_External_Validation_DataRepository;
 _unitOfWork = unitOfWork;
}
#region ILAP_External_Validation_DataService Members
public IEnumerable<LAP_External_Validation_Data> GetLAP_External_Validation_Datas()
{
 return _LAP_External_Validation_DataRepository.GetAll();
}
public IQueryable<LAP_External_Validation_Data> GetLAP_External_Validation_Datas(Expression<Func<LAP_External_Validation_Data, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _LAP_External_Validation_DataRepository.GetMany(where);
}
public LAP_External_Validation_Data GetLAP_External_Validation_DataById(int id)
{
 return _LAP_External_Validation_DataRepository.GetById(id);
}
public void InsertLAP_External_Validation_Data(LAP_External_Validation_Data objLAP_External_Validation_Data)
{
_LAP_External_Validation_DataRepository.Add(objLAP_External_Validation_Data);
_unitOfWork.Commit();
}
public void InsertBulkLAP_External_Validation_Data(IEnumerable<LAP_External_Validation_Data> objLAP_External_Validation_Data)
{
foreach (var item in objLAP_External_Validation_Data)
{
 _LAP_External_Validation_DataRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateLAP_External_Validation_Data(LAP_External_Validation_Data objLAP_External_Validation_Data)
{
   _LAP_External_Validation_DataRepository.Update(objLAP_External_Validation_Data);
   _unitOfWork.Commit();
 }
public void DeleteLAP_External_Validation_Data(LAP_External_Validation_Data objLAP_External_Validation_Data)
{
    _LAP_External_Validation_DataRepository.Delete(objLAP_External_Validation_Data);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _LAP_External_Validation_DataRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _LAP_External_Validation_DataRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_LAP_External_Validation_DataRepository != null)
       {
           _LAP_External_Validation_DataRepository.Dispose();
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
 ~LAP_External_Validation_DataService()
 {
     Dispose();
 }
}
}
