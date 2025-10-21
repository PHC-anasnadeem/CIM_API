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
public class tblDirectorateService : ItblDirectorateService
{
private readonly ItblDirectorateRepository _tblDirectorateRepository;
private readonly IUnitofWork _unitOfWork;
public tblDirectorateService(ItblDirectorateRepository objtblDirectorateRepository, IUnitofWork unitOfWork)
{
 _tblDirectorateRepository = objtblDirectorateRepository;
 _unitOfWork = unitOfWork;
}
#region ItblDirectorateService Members
public IEnumerable<tblDirectorate> GettblDirectorates()
{
 return _tblDirectorateRepository.GetAll();
}
public IQueryable<tblDirectorate> GettblDirectorates(Expression<Func<tblDirectorate, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblDirectorateRepository.GetMany(where);
}
public tblDirectorate GettblDirectorateById(int id)
{
 return _tblDirectorateRepository.GetById(id);
}
public void InserttblDirectorate(tblDirectorate objtblDirectorate)
{
_tblDirectorateRepository.Add(objtblDirectorate);
_unitOfWork.Commit();
}
public void InsertBulktblDirectorate(IEnumerable<tblDirectorate> objtblDirectorate)
{
foreach (var item in objtblDirectorate)
{
 _tblDirectorateRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblDirectorate(tblDirectorate objtblDirectorate)
{
   _tblDirectorateRepository.Update(objtblDirectorate);
   _unitOfWork.Commit();
 }
public void DeletetblDirectorate(tblDirectorate objtblDirectorate)
{
    _tblDirectorateRepository.Delete(objtblDirectorate);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblDirectorateRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblDirectorateRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblDirectorateRepository != null)
       {
           _tblDirectorateRepository.Dispose();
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
 ~tblDirectorateService()
 {
     Dispose();
 }
}
}
