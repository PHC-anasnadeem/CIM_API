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
public class tblFineDiscountedByService : ItblFineDiscountedByService
{
private readonly ItblFineDiscountedByRepository _tblFineDiscountedByRepository;
private readonly IUnitofWork _unitOfWork;
public tblFineDiscountedByService(ItblFineDiscountedByRepository objtblFineDiscountedByRepository, IUnitofWork unitOfWork)
{
 _tblFineDiscountedByRepository = objtblFineDiscountedByRepository;
 _unitOfWork = unitOfWork;
}
#region ItblFineDiscountedByService Members
public IEnumerable<tblFineDiscountedBy> GettblFineDiscountedBys()
{
 return _tblFineDiscountedByRepository.GetAll();
}
public IQueryable<tblFineDiscountedBy> GettblFineDiscountedBys(Expression<Func<tblFineDiscountedBy, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblFineDiscountedByRepository.GetMany(where);
}
public tblFineDiscountedBy GettblFineDiscountedByById(int id)
{
 return _tblFineDiscountedByRepository.GetById(id);
}
public void InserttblFineDiscountedBy(tblFineDiscountedBy objtblFineDiscountedBy)
{
_tblFineDiscountedByRepository.Add(objtblFineDiscountedBy);
_unitOfWork.Commit();
}
public void InsertBulktblFineDiscountedBy(IEnumerable<tblFineDiscountedBy> objtblFineDiscountedBy)
{
foreach (var item in objtblFineDiscountedBy)
{
 _tblFineDiscountedByRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblFineDiscountedBy(tblFineDiscountedBy objtblFineDiscountedBy)
{
   _tblFineDiscountedByRepository.Update(objtblFineDiscountedBy);
   _unitOfWork.Commit();
 }
public void DeletetblFineDiscountedBy(tblFineDiscountedBy objtblFineDiscountedBy)
{
    _tblFineDiscountedByRepository.Delete(objtblFineDiscountedBy);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblFineDiscountedByRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblFineDiscountedByRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblFineDiscountedByRepository != null)
       {
           _tblFineDiscountedByRepository.Dispose();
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
 ~tblFineDiscountedByService()
 {
     Dispose();
 }
}
}
