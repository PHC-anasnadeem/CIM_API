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
public class tblComplaint_MultiRecService : ItblComplaint_MultiRecService
{
private readonly ItblComplaint_MultiRecRepository _tblComplaint_MultiRecRepository;
private readonly IUnitofWork _unitOfWork;
public tblComplaint_MultiRecService(ItblComplaint_MultiRecRepository objtblComplaint_MultiRecRepository, IUnitofWork unitOfWork)
{
 _tblComplaint_MultiRecRepository = objtblComplaint_MultiRecRepository;
 _unitOfWork = unitOfWork;
}
#region ItblComplaint_MultiRecService Members
public IEnumerable<tblComplaint_MultiRec> GettblComplaint_MultiRecs()
{
 return _tblComplaint_MultiRecRepository.GetAll();
}
public IQueryable<tblComplaint_MultiRec> GettblComplaint_MultiRecs(Expression<Func<tblComplaint_MultiRec, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblComplaint_MultiRecRepository.GetMany(where);
}
public tblComplaint_MultiRec GettblComplaint_MultiRecById(int id)
{
 return _tblComplaint_MultiRecRepository.GetById(id);
}
public void InserttblComplaint_MultiRec(tblComplaint_MultiRec objtblComplaint_MultiRec)
{
_tblComplaint_MultiRecRepository.Add(objtblComplaint_MultiRec);
_unitOfWork.Commit();
}
public void InsertBulktblComplaint_MultiRec(IEnumerable<tblComplaint_MultiRec> objtblComplaint_MultiRec)
{
foreach (var item in objtblComplaint_MultiRec)
{
 _tblComplaint_MultiRecRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblComplaint_MultiRec(tblComplaint_MultiRec objtblComplaint_MultiRec)
{
   _tblComplaint_MultiRecRepository.Update(objtblComplaint_MultiRec);
   _unitOfWork.Commit();
 }
public void DeletetblComplaint_MultiRec(tblComplaint_MultiRec objtblComplaint_MultiRec)
{
    _tblComplaint_MultiRecRepository.Delete(objtblComplaint_MultiRec);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblComplaint_MultiRecRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblComplaint_MultiRecRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblComplaint_MultiRecRepository != null)
       {
           _tblComplaint_MultiRecRepository.Dispose();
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
 ~tblComplaint_MultiRecService()
 {
     Dispose();
 }
}
}
