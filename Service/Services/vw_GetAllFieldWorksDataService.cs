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
public class vw_GetAllFieldWorksDataService : Ivw_GetAllFieldWorksDataService
{
private readonly Ivw_GetAllFieldWorksDataRepository _vw_GetAllFieldWorksDataRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetAllFieldWorksDataService(Ivw_GetAllFieldWorksDataRepository objvw_GetAllFieldWorksDataRepository, IUnitofWork unitOfWork)
{
 _vw_GetAllFieldWorksDataRepository = objvw_GetAllFieldWorksDataRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetAllFieldWorksDataService Members
public IEnumerable<vw_GetAllFieldWorksData> Getvw_GetAllFieldWorksDatas()
{
 return _vw_GetAllFieldWorksDataRepository.GetAll();
}
public IQueryable<vw_GetAllFieldWorksData> Getvw_GetAllFieldWorksDatas(Expression<Func<vw_GetAllFieldWorksData, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetAllFieldWorksDataRepository.GetMany(where);
}
public vw_GetAllFieldWorksData Getvw_GetAllFieldWorksDataById(int id)
{
 return _vw_GetAllFieldWorksDataRepository.GetById(id);
}
public void Insertvw_GetAllFieldWorksData(vw_GetAllFieldWorksData objvw_GetAllFieldWorksData)
{
_vw_GetAllFieldWorksDataRepository.Add(objvw_GetAllFieldWorksData);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetAllFieldWorksData(IEnumerable<vw_GetAllFieldWorksData> objvw_GetAllFieldWorksData)
{
foreach (var item in objvw_GetAllFieldWorksData)
{
 _vw_GetAllFieldWorksDataRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetAllFieldWorksData(vw_GetAllFieldWorksData objvw_GetAllFieldWorksData)
{
   _vw_GetAllFieldWorksDataRepository.Update(objvw_GetAllFieldWorksData);
   _unitOfWork.Commit();
 }
public void Deletevw_GetAllFieldWorksData(vw_GetAllFieldWorksData objvw_GetAllFieldWorksData)
{
    _vw_GetAllFieldWorksDataRepository.Delete(objvw_GetAllFieldWorksData);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetAllFieldWorksDataRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetAllFieldWorksDataRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetAllFieldWorksDataRepository != null)
       {
           _vw_GetAllFieldWorksDataRepository.Dispose();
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
 ~vw_GetAllFieldWorksDataService()
 {
     Dispose();
 }
}
}
