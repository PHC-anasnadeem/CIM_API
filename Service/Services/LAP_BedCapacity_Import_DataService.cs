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
public class LAP_BedCapacity_Import_DataService : ILAP_BedCapacity_Import_DataService
{
private readonly ILAP_BedCapacity_Import_DataRepository _LAP_BedCapacity_Import_DataRepository;
private readonly IUnitofWork _unitOfWork;
public LAP_BedCapacity_Import_DataService(ILAP_BedCapacity_Import_DataRepository objLAP_BedCapacity_Import_DataRepository, IUnitofWork unitOfWork)
{
 _LAP_BedCapacity_Import_DataRepository = objLAP_BedCapacity_Import_DataRepository;
 _unitOfWork = unitOfWork;
}
#region ILAP_BedCapacity_Import_DataService Members
public IEnumerable<LAP_BedCapacity_Import_Data> GetLAP_BedCapacity_Import_Datas()
{
 return _LAP_BedCapacity_Import_DataRepository.GetAll();
}
public IQueryable<LAP_BedCapacity_Import_Data> GetLAP_BedCapacity_Import_Datas(Expression<Func<LAP_BedCapacity_Import_Data, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _LAP_BedCapacity_Import_DataRepository.GetMany(where);
}
public LAP_BedCapacity_Import_Data GetLAP_BedCapacity_Import_DataById(int id)
{
 return _LAP_BedCapacity_Import_DataRepository.GetById(id);
}
public void InsertLAP_BedCapacity_Import_Data(LAP_BedCapacity_Import_Data objLAP_BedCapacity_Import_Data)
{
_LAP_BedCapacity_Import_DataRepository.Add(objLAP_BedCapacity_Import_Data);
_unitOfWork.Commit();
}
public void InsertBulkLAP_BedCapacity_Import_Data(IEnumerable<LAP_BedCapacity_Import_Data> objLAP_BedCapacity_Import_Data)
{
foreach (var item in objLAP_BedCapacity_Import_Data)
{
 _LAP_BedCapacity_Import_DataRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateLAP_BedCapacity_Import_Data(LAP_BedCapacity_Import_Data objLAP_BedCapacity_Import_Data)
{
   _LAP_BedCapacity_Import_DataRepository.Update(objLAP_BedCapacity_Import_Data);
   _unitOfWork.Commit();
 }
public void DeleteLAP_BedCapacity_Import_Data(LAP_BedCapacity_Import_Data objLAP_BedCapacity_Import_Data)
{
    _LAP_BedCapacity_Import_DataRepository.Delete(objLAP_BedCapacity_Import_Data);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _LAP_BedCapacity_Import_DataRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _LAP_BedCapacity_Import_DataRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_LAP_BedCapacity_Import_DataRepository != null)
       {
           _LAP_BedCapacity_Import_DataRepository.Dispose();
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
 ~LAP_BedCapacity_Import_DataService()
 {
     Dispose();
 }
}
}
