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
public class tblFacilitatorDataService : ItblFacilitatorDataService
{
private readonly ItblFacilitatorDataRepository _tblFacilitatorDataRepository;
private readonly IUnitofWork _unitOfWork;
public tblFacilitatorDataService(ItblFacilitatorDataRepository objtblFacilitatorDataRepository, IUnitofWork unitOfWork)
{
 _tblFacilitatorDataRepository = objtblFacilitatorDataRepository;
 _unitOfWork = unitOfWork;
}
#region ItblFacilitatorDataService Members
public IEnumerable<tblFacilitatorData> GettblFacilitatorDatas()
{
 return _tblFacilitatorDataRepository.GetAll();
}
public IQueryable<tblFacilitatorData> GettblFacilitatorDatas(Expression<Func<tblFacilitatorData, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblFacilitatorDataRepository.GetMany(where);
}
public tblFacilitatorData GettblFacilitatorDataById(int id)
{
 return _tblFacilitatorDataRepository.GetById(id);
}
public void InserttblFacilitatorData(tblFacilitatorData objtblFacilitatorData)
{
_tblFacilitatorDataRepository.Add(objtblFacilitatorData);
_unitOfWork.Commit();
}
public void InsertBulktblFacilitatorData(IEnumerable<tblFacilitatorData> objtblFacilitatorData)
{
foreach (var item in objtblFacilitatorData)
{
 _tblFacilitatorDataRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblFacilitatorData(tblFacilitatorData objtblFacilitatorData)
{
   _tblFacilitatorDataRepository.Update(objtblFacilitatorData);
   _unitOfWork.Commit();
 }
public void DeletetblFacilitatorData(tblFacilitatorData objtblFacilitatorData)
{
    _tblFacilitatorDataRepository.Delete(objtblFacilitatorData);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblFacilitatorDataRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblFacilitatorDataRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblFacilitatorDataRepository != null)
       {
           _tblFacilitatorDataRepository.Dispose();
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
 ~tblFacilitatorDataService()
 {
     Dispose();
 }
}
}
