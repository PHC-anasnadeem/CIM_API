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
public class LAP_Offsite_DataService : ILAP_Offsite_DataService
{
private readonly ILAP_Offsite_DataRepository _LAP_Offsite_DataRepository;
private readonly IUnitofWork _unitOfWork;
public LAP_Offsite_DataService(ILAP_Offsite_DataRepository objLAP_Offsite_DataRepository, IUnitofWork unitOfWork)
{
 _LAP_Offsite_DataRepository = objLAP_Offsite_DataRepository;
 _unitOfWork = unitOfWork;
}
#region ILAP_Offsite_DataService Members
public IEnumerable<LAP_Offsite_Data> GetLAP_Offsite_Datas()
{
 return _LAP_Offsite_DataRepository.GetAll();
}
public IQueryable<LAP_Offsite_Data> GetLAP_Offsite_Datas(Expression<Func<LAP_Offsite_Data, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _LAP_Offsite_DataRepository.GetMany(where);
}
public LAP_Offsite_Data GetLAP_Offsite_DataById(int id)
{
 return _LAP_Offsite_DataRepository.GetById(id);
}
public void InsertLAP_Offsite_Data(LAP_Offsite_Data objLAP_Offsite_Data)
{
_LAP_Offsite_DataRepository.Add(objLAP_Offsite_Data);
_unitOfWork.Commit();
}
public void InsertBulkLAP_Offsite_Data(IEnumerable<LAP_Offsite_Data> objLAP_Offsite_Data)
{
foreach (var item in objLAP_Offsite_Data)
{
 _LAP_Offsite_DataRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateLAP_Offsite_Data(LAP_Offsite_Data objLAP_Offsite_Data)
{
   _LAP_Offsite_DataRepository.Update(objLAP_Offsite_Data);
   _unitOfWork.Commit();
 }
public void DeleteLAP_Offsite_Data(LAP_Offsite_Data objLAP_Offsite_Data)
{
    _LAP_Offsite_DataRepository.Delete(objLAP_Offsite_Data);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _LAP_Offsite_DataRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _LAP_Offsite_DataRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_LAP_Offsite_DataRepository != null)
       {
           _LAP_Offsite_DataRepository.Dispose();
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
 ~LAP_Offsite_DataService()
 {
     Dispose();
 }
}
}
