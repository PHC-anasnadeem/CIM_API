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
public class vw_GetCensusAllDataService : Ivw_GetCensusAllDataService
{
private readonly Ivw_GetCensusAllDataRepository _vw_GetCensusAllDataRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetCensusAllDataService(Ivw_GetCensusAllDataRepository objvw_GetCensusAllDataRepository, IUnitofWork unitOfWork)
{
 _vw_GetCensusAllDataRepository = objvw_GetCensusAllDataRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetCensusAllDataService Members
public IEnumerable<vw_GetCensusAllData> Getvw_GetCensusAllDatas()
{
 return _vw_GetCensusAllDataRepository.GetAll();
}
public IQueryable<vw_GetCensusAllData> Getvw_GetCensusAllDatas(Expression<Func<vw_GetCensusAllData, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetCensusAllDataRepository.GetMany(where);
}
public vw_GetCensusAllData Getvw_GetCensusAllDataById(int id)
{
 return _vw_GetCensusAllDataRepository.GetById(id);
}
public void Insertvw_GetCensusAllData(vw_GetCensusAllData objvw_GetCensusAllData)
{
_vw_GetCensusAllDataRepository.Add(objvw_GetCensusAllData);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetCensusAllData(IEnumerable<vw_GetCensusAllData> objvw_GetCensusAllData)
{
foreach (var item in objvw_GetCensusAllData)
{
 _vw_GetCensusAllDataRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetCensusAllData(vw_GetCensusAllData objvw_GetCensusAllData)
{
   _vw_GetCensusAllDataRepository.Update(objvw_GetCensusAllData);
   _unitOfWork.Commit();
 }
public void Deletevw_GetCensusAllData(vw_GetCensusAllData objvw_GetCensusAllData)
{
    _vw_GetCensusAllDataRepository.Delete(objvw_GetCensusAllData);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetCensusAllDataRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetCensusAllDataRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetCensusAllDataRepository != null)
       {
           _vw_GetCensusAllDataRepository.Dispose();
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
 ~vw_GetCensusAllDataService()
 {
     Dispose();
 }
}
}
