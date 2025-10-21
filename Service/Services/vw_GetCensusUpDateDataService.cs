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
public class vw_GetCensusUpDateDataService : Ivw_GetCensusUpDateDataService
{
private readonly Ivw_GetCensusUpDateDataRepository _vw_GetCensusUpDateDataRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetCensusUpDateDataService(Ivw_GetCensusUpDateDataRepository objvw_GetCensusUpDateDataRepository, IUnitofWork unitOfWork)
{
 _vw_GetCensusUpDateDataRepository = objvw_GetCensusUpDateDataRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetCensusUpDateDataService Members
public IEnumerable<vw_GetCensusUpDateData> Getvw_GetCensusUpDateDatas()
{
 return _vw_GetCensusUpDateDataRepository.GetAll();
}
public IQueryable<vw_GetCensusUpDateData> Getvw_GetCensusUpDateDatas(Expression<Func<vw_GetCensusUpDateData, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetCensusUpDateDataRepository.GetMany(where);
}
public vw_GetCensusUpDateData Getvw_GetCensusUpDateDataById(int id)
{
 return _vw_GetCensusUpDateDataRepository.GetById(id);
}
public void Insertvw_GetCensusUpDateData(vw_GetCensusUpDateData objvw_GetCensusUpDateData)
{
_vw_GetCensusUpDateDataRepository.Add(objvw_GetCensusUpDateData);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetCensusUpDateData(IEnumerable<vw_GetCensusUpDateData> objvw_GetCensusUpDateData)
{
foreach (var item in objvw_GetCensusUpDateData)
{
 _vw_GetCensusUpDateDataRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetCensusUpDateData(vw_GetCensusUpDateData objvw_GetCensusUpDateData)
{
   _vw_GetCensusUpDateDataRepository.Update(objvw_GetCensusUpDateData);
   _unitOfWork.Commit();
 }
public void Deletevw_GetCensusUpDateData(vw_GetCensusUpDateData objvw_GetCensusUpDateData)
{
    _vw_GetCensusUpDateDataRepository.Delete(objvw_GetCensusUpDateData);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetCensusUpDateDataRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetCensusUpDateDataRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetCensusUpDateDataRepository != null)
       {
           _vw_GetCensusUpDateDataRepository.Dispose();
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
 ~vw_GetCensusUpDateDataService()
 {
     Dispose();
 }
}
}
