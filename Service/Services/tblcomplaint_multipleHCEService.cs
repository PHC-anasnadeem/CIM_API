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
public class tblcomplaint_multipleHCEService : Itblcomplaint_multipleHCEService
{
private readonly Itblcomplaint_multipleHCERepository _tblcomplaint_multipleHCERepository;
private readonly IUnitofWork _unitOfWork;
public tblcomplaint_multipleHCEService(Itblcomplaint_multipleHCERepository objtblcomplaint_multipleHCERepository, IUnitofWork unitOfWork)
{
 _tblcomplaint_multipleHCERepository = objtblcomplaint_multipleHCERepository;
 _unitOfWork = unitOfWork;
}
#region Itblcomplaint_multipleHCEService Members
public IEnumerable<tblcomplaint_multipleHCE> Gettblcomplaint_multipleHCEs()
{
 return _tblcomplaint_multipleHCERepository.GetAll();
}
public IQueryable<tblcomplaint_multipleHCE> Gettblcomplaint_multipleHCEs(Expression<Func<tblcomplaint_multipleHCE, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblcomplaint_multipleHCERepository.GetMany(where);
}
public tblcomplaint_multipleHCE Gettblcomplaint_multipleHCEById(int id)
{
 return _tblcomplaint_multipleHCERepository.GetById(id);
}
public void Inserttblcomplaint_multipleHCE(tblcomplaint_multipleHCE objtblcomplaint_multipleHCE)
{
_tblcomplaint_multipleHCERepository.Add(objtblcomplaint_multipleHCE);
_unitOfWork.Commit();
}
public void InsertBulktblcomplaint_multipleHCE(IEnumerable<tblcomplaint_multipleHCE> objtblcomplaint_multipleHCE)
{
foreach (var item in objtblcomplaint_multipleHCE)
{
 _tblcomplaint_multipleHCERepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatetblcomplaint_multipleHCE(tblcomplaint_multipleHCE objtblcomplaint_multipleHCE)
{
   _tblcomplaint_multipleHCERepository.Update(objtblcomplaint_multipleHCE);
   _unitOfWork.Commit();
 }
public void Deletetblcomplaint_multipleHCE(tblcomplaint_multipleHCE objtblcomplaint_multipleHCE)
{
    _tblcomplaint_multipleHCERepository.Delete(objtblcomplaint_multipleHCE);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblcomplaint_multipleHCERepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblcomplaint_multipleHCERepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblcomplaint_multipleHCERepository != null)
       {
           _tblcomplaint_multipleHCERepository.Dispose();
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
 ~tblcomplaint_multipleHCEService()
 {
     Dispose();
 }
}
}
