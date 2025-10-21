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
public class tblCounselService : ItblCounselService
{
private readonly ItblCounselRepository _tblCounselRepository;
private readonly IUnitofWork _unitOfWork;
public tblCounselService(ItblCounselRepository objtblCounselRepository, IUnitofWork unitOfWork)
{
 _tblCounselRepository = objtblCounselRepository;
 _unitOfWork = unitOfWork;
}
#region ItblCounselService Members
public IEnumerable<tblCounsel> GettblCounsels()
{
 return _tblCounselRepository.GetAll();
}
public IQueryable<tblCounsel> GettblCounsels(Expression<Func<tblCounsel, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblCounselRepository.GetMany(where);
}
public tblCounsel GettblCounselById(int id)
{
 return _tblCounselRepository.GetById(id);
}
public void InserttblCounsel(tblCounsel objtblCounsel)
{
_tblCounselRepository.Add(objtblCounsel);
_unitOfWork.Commit();
}
public void InsertBulktblCounsel(IEnumerable<tblCounsel> objtblCounsel)
{
foreach (var item in objtblCounsel)
{
 _tblCounselRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblCounsel(tblCounsel objtblCounsel)
{
   _tblCounselRepository.Update(objtblCounsel);
   _unitOfWork.Commit();
 }
public void DeletetblCounsel(tblCounsel objtblCounsel)
{
    _tblCounselRepository.Delete(objtblCounsel);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblCounselRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblCounselRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblCounselRepository != null)
       {
           _tblCounselRepository.Dispose();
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
 ~tblCounselService()
 {
     Dispose();
 }
}
}
