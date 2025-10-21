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
public class LAP_BuildingPlan_Import_DataService : ILAP_BuildingPlan_Import_DataService
{
private readonly ILAP_BuildingPlan_Import_DataRepository _LAP_BuildingPlan_Import_DataRepository;
private readonly IUnitofWork _unitOfWork;
public LAP_BuildingPlan_Import_DataService(ILAP_BuildingPlan_Import_DataRepository objLAP_BuildingPlan_Import_DataRepository, IUnitofWork unitOfWork)
{
 _LAP_BuildingPlan_Import_DataRepository = objLAP_BuildingPlan_Import_DataRepository;
 _unitOfWork = unitOfWork;
}
#region ILAP_BuildingPlan_Import_DataService Members
public IEnumerable<LAP_BuildingPlan_Import_Data> GetLAP_BuildingPlan_Import_Datas()
{
 return _LAP_BuildingPlan_Import_DataRepository.GetAll();
}
public IQueryable<LAP_BuildingPlan_Import_Data> GetLAP_BuildingPlan_Import_Datas(Expression<Func<LAP_BuildingPlan_Import_Data, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _LAP_BuildingPlan_Import_DataRepository.GetMany(where);
}
public LAP_BuildingPlan_Import_Data GetLAP_BuildingPlan_Import_DataById(int id)
{
 return _LAP_BuildingPlan_Import_DataRepository.GetById(id);
}
public void InsertLAP_BuildingPlan_Import_Data(LAP_BuildingPlan_Import_Data objLAP_BuildingPlan_Import_Data)
{
_LAP_BuildingPlan_Import_DataRepository.Add(objLAP_BuildingPlan_Import_Data);
_unitOfWork.Commit();
}
public void InsertBulkLAP_BuildingPlan_Import_Data(IEnumerable<LAP_BuildingPlan_Import_Data> objLAP_BuildingPlan_Import_Data)
{
foreach (var item in objLAP_BuildingPlan_Import_Data)
{
 _LAP_BuildingPlan_Import_DataRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateLAP_BuildingPlan_Import_Data(LAP_BuildingPlan_Import_Data objLAP_BuildingPlan_Import_Data)
{
   _LAP_BuildingPlan_Import_DataRepository.Update(objLAP_BuildingPlan_Import_Data);
   _unitOfWork.Commit();
 }
public void DeleteLAP_BuildingPlan_Import_Data(LAP_BuildingPlan_Import_Data objLAP_BuildingPlan_Import_Data)
{
    _LAP_BuildingPlan_Import_DataRepository.Delete(objLAP_BuildingPlan_Import_Data);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _LAP_BuildingPlan_Import_DataRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _LAP_BuildingPlan_Import_DataRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_LAP_BuildingPlan_Import_DataRepository != null)
       {
           _LAP_BuildingPlan_Import_DataRepository.Dispose();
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
 ~LAP_BuildingPlan_Import_DataService()
 {
     Dispose();
 }
}
}
