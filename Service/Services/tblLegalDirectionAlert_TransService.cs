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
public class tblLegalDirectionAlert_TransService : ItblLegalDirectionAlert_TransService
{
private readonly ItblLegalDirectionAlert_TransRepository _tblLegalDirectionAlert_TransRepository;
private readonly IUnitofWork _unitOfWork;
public tblLegalDirectionAlert_TransService(ItblLegalDirectionAlert_TransRepository objtblLegalDirectionAlert_TransRepository, IUnitofWork unitOfWork)
{
 _tblLegalDirectionAlert_TransRepository = objtblLegalDirectionAlert_TransRepository;
 _unitOfWork = unitOfWork;
}
#region ItblLegalDirectionAlert_TransService Members
public IEnumerable<tblLegalDirectionAlert_Trans> GettblLegalDirectionAlert_Transs()
{
 return _tblLegalDirectionAlert_TransRepository.GetAll();
}
public IQueryable<tblLegalDirectionAlert_Trans> GettblLegalDirectionAlert_Transs(Expression<Func<tblLegalDirectionAlert_Trans, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblLegalDirectionAlert_TransRepository.GetMany(where);
}
public tblLegalDirectionAlert_Trans GettblLegalDirectionAlert_TransById(int id)
{
 return _tblLegalDirectionAlert_TransRepository.GetById(id);
}
public void InserttblLegalDirectionAlert_Trans(tblLegalDirectionAlert_Trans objtblLegalDirectionAlert_Trans)
{
_tblLegalDirectionAlert_TransRepository.Add(objtblLegalDirectionAlert_Trans);
_unitOfWork.Commit();
}
public void InsertBulktblLegalDirectionAlert_Trans(IEnumerable<tblLegalDirectionAlert_Trans> objtblLegalDirectionAlert_Trans)
{
foreach (var item in objtblLegalDirectionAlert_Trans)
{
 _tblLegalDirectionAlert_TransRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblLegalDirectionAlert_Trans(tblLegalDirectionAlert_Trans objtblLegalDirectionAlert_Trans)
{
   _tblLegalDirectionAlert_TransRepository.Update(objtblLegalDirectionAlert_Trans);
   _unitOfWork.Commit();
 }
public void DeletetblLegalDirectionAlert_Trans(tblLegalDirectionAlert_Trans objtblLegalDirectionAlert_Trans)
{
    _tblLegalDirectionAlert_TransRepository.Delete(objtblLegalDirectionAlert_Trans);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblLegalDirectionAlert_TransRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblLegalDirectionAlert_TransRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblLegalDirectionAlert_TransRepository != null)
       {
           _tblLegalDirectionAlert_TransRepository.Dispose();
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
 ~tblLegalDirectionAlert_TransService()
 {
     Dispose();
 }
}
}
