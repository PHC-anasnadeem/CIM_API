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
public class vw_GetCensus_PhoneCallAllDataService : Ivw_GetCensus_PhoneCallAllDataService
{
private readonly Ivw_GetCensus_PhoneCallAllDataRepository _vw_GetCensus_PhoneCallAllDataRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetCensus_PhoneCallAllDataService(Ivw_GetCensus_PhoneCallAllDataRepository objvw_GetCensus_PhoneCallAllDataRepository, IUnitofWork unitOfWork)
{
 _vw_GetCensus_PhoneCallAllDataRepository = objvw_GetCensus_PhoneCallAllDataRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetCensus_PhoneCallAllDataService Members
public IEnumerable<vw_GetCensus_PhoneCallAllData> Getvw_GetCensus_PhoneCallAllDatas()
{
 return _vw_GetCensus_PhoneCallAllDataRepository.GetAll();
}
public IQueryable<vw_GetCensus_PhoneCallAllData> Getvw_GetCensus_PhoneCallAllDatas(Expression<Func<vw_GetCensus_PhoneCallAllData, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetCensus_PhoneCallAllDataRepository.GetMany(where);
}
public vw_GetCensus_PhoneCallAllData Getvw_GetCensus_PhoneCallAllDataById(int id)
{
 return _vw_GetCensus_PhoneCallAllDataRepository.GetById(id);
}
public void Insertvw_GetCensus_PhoneCallAllData(vw_GetCensus_PhoneCallAllData objvw_GetCensus_PhoneCallAllData)
{
_vw_GetCensus_PhoneCallAllDataRepository.Add(objvw_GetCensus_PhoneCallAllData);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetCensus_PhoneCallAllData(IEnumerable<vw_GetCensus_PhoneCallAllData> objvw_GetCensus_PhoneCallAllData)
{
foreach (var item in objvw_GetCensus_PhoneCallAllData)
{
 _vw_GetCensus_PhoneCallAllDataRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetCensus_PhoneCallAllData(vw_GetCensus_PhoneCallAllData objvw_GetCensus_PhoneCallAllData)
{
   _vw_GetCensus_PhoneCallAllDataRepository.Update(objvw_GetCensus_PhoneCallAllData);
   _unitOfWork.Commit();
 }
public void Deletevw_GetCensus_PhoneCallAllData(vw_GetCensus_PhoneCallAllData objvw_GetCensus_PhoneCallAllData)
{
    _vw_GetCensus_PhoneCallAllDataRepository.Delete(objvw_GetCensus_PhoneCallAllData);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetCensus_PhoneCallAllDataRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetCensus_PhoneCallAllDataRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetCensus_PhoneCallAllDataRepository != null)
       {
           _vw_GetCensus_PhoneCallAllDataRepository.Dispose();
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
 ~vw_GetCensus_PhoneCallAllDataService()
 {
     Dispose();
 }
}
}
