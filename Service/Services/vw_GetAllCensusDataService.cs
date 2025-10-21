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
public class vw_GetAllCensusDataService : Ivw_GetAllCensusDataService
{
private readonly Ivw_GetAllCensusDataRepository _vw_GetAllCensusDataRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetAllCensusDataService(Ivw_GetAllCensusDataRepository objvw_GetAllCensusDataRepository, IUnitofWork unitOfWork)
{
 _vw_GetAllCensusDataRepository = objvw_GetAllCensusDataRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetAllCensusDataService Members
public IEnumerable<vw_GetAllCensusData> Getvw_GetAllCensusDatas()
{
 return _vw_GetAllCensusDataRepository.GetAll();
}
public IQueryable<vw_GetAllCensusData> Getvw_GetAllCensusDatas(Expression<Func<vw_GetAllCensusData, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetAllCensusDataRepository.GetMany(where);
}
public vw_GetAllCensusData Getvw_GetAllCensusDataById(int id)
{
 return _vw_GetAllCensusDataRepository.GetById(id);
}
public void Insertvw_GetAllCensusData(vw_GetAllCensusData objvw_GetAllCensusData)
{
_vw_GetAllCensusDataRepository.Add(objvw_GetAllCensusData);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetAllCensusData(IEnumerable<vw_GetAllCensusData> objvw_GetAllCensusData)
{
foreach (var item in objvw_GetAllCensusData)
{
 _vw_GetAllCensusDataRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetAllCensusData(vw_GetAllCensusData objvw_GetAllCensusData)
{
   _vw_GetAllCensusDataRepository.Update(objvw_GetAllCensusData);
   _unitOfWork.Commit();
 }
public void Deletevw_GetAllCensusData(vw_GetAllCensusData objvw_GetAllCensusData)
{
    _vw_GetAllCensusDataRepository.Delete(objvw_GetAllCensusData);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetAllCensusDataRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetAllCensusDataRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetAllCensusDataRepository != null)
       {
           _vw_GetAllCensusDataRepository.Dispose();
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
 ~vw_GetAllCensusDataService()
 {
     Dispose();
 }
}
}
