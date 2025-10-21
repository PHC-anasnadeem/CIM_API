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
public class vw_GetPHC_CensusCombineDataService : Ivw_GetPHC_CensusCombineDataService
{
private readonly Ivw_GetPHC_CensusCombineDataRepository _vw_GetPHC_CensusCombineDataRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetPHC_CensusCombineDataService(Ivw_GetPHC_CensusCombineDataRepository objvw_GetPHC_CensusCombineDataRepository, IUnitofWork unitOfWork)
{
 _vw_GetPHC_CensusCombineDataRepository = objvw_GetPHC_CensusCombineDataRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetPHC_CensusCombineDataService Members
public IEnumerable<vw_GetPHC_CensusCombineData> Getvw_GetPHC_CensusCombineDatas()
{
 return _vw_GetPHC_CensusCombineDataRepository.GetAll();
}
public IQueryable<vw_GetPHC_CensusCombineData> Getvw_GetPHC_CensusCombineDatas(Expression<Func<vw_GetPHC_CensusCombineData, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetPHC_CensusCombineDataRepository.GetMany(where);
}
public vw_GetPHC_CensusCombineData Getvw_GetPHC_CensusCombineDataById(int id)
{
 return _vw_GetPHC_CensusCombineDataRepository.GetById(id);
}
public void Insertvw_GetPHC_CensusCombineData(vw_GetPHC_CensusCombineData objvw_GetPHC_CensusCombineData)
{
_vw_GetPHC_CensusCombineDataRepository.Add(objvw_GetPHC_CensusCombineData);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetPHC_CensusCombineData(IEnumerable<vw_GetPHC_CensusCombineData> objvw_GetPHC_CensusCombineData)
{
foreach (var item in objvw_GetPHC_CensusCombineData)
{
 _vw_GetPHC_CensusCombineDataRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetPHC_CensusCombineData(vw_GetPHC_CensusCombineData objvw_GetPHC_CensusCombineData)
{
   _vw_GetPHC_CensusCombineDataRepository.Update(objvw_GetPHC_CensusCombineData);
   _unitOfWork.Commit();
 }
public void Deletevw_GetPHC_CensusCombineData(vw_GetPHC_CensusCombineData objvw_GetPHC_CensusCombineData)
{
    _vw_GetPHC_CensusCombineDataRepository.Delete(objvw_GetPHC_CensusCombineData);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetPHC_CensusCombineDataRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetPHC_CensusCombineDataRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetPHC_CensusCombineDataRepository != null)
       {
           _vw_GetPHC_CensusCombineDataRepository.Dispose();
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
 ~vw_GetPHC_CensusCombineDataService()
 {
     Dispose();
 }
}
}
