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
public class tblLegalDirectionService : ItblLegalDirectionService
{
private readonly ItblLegalDirectionRepository _tblLegalDirectionRepository;
private readonly IUnitofWork _unitOfWork;
public tblLegalDirectionService(ItblLegalDirectionRepository objtblLegalDirectionRepository, IUnitofWork unitOfWork)
{
 _tblLegalDirectionRepository = objtblLegalDirectionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblLegalDirectionService Members
public IEnumerable<tblLegalDirection> GettblLegalDirections()
{
 return _tblLegalDirectionRepository.GetAll();
}
public IQueryable<tblLegalDirection> GettblLegalDirections(Expression<Func<tblLegalDirection, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblLegalDirectionRepository.GetMany(where);
}
public tblLegalDirection GettblLegalDirectionById(int id)
{
 return _tblLegalDirectionRepository.GetById(id);
}
public void InserttblLegalDirection(tblLegalDirection objtblLegalDirection)
{
_tblLegalDirectionRepository.Add(objtblLegalDirection);
_unitOfWork.Commit();
}
public void InsertBulktblLegalDirection(IEnumerable<tblLegalDirection> objtblLegalDirection)
{
foreach (var item in objtblLegalDirection)
{
 _tblLegalDirectionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblLegalDirection(tblLegalDirection objtblLegalDirection)
{
   _tblLegalDirectionRepository.Update(objtblLegalDirection);
   _unitOfWork.Commit();
 }
public void DeletetblLegalDirection(tblLegalDirection objtblLegalDirection)
{
    _tblLegalDirectionRepository.Delete(objtblLegalDirection);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblLegalDirectionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblLegalDirectionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblLegalDirectionRepository != null)
       {
           _tblLegalDirectionRepository.Dispose();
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
 ~tblLegalDirectionService()
 {
     Dispose();
 }
}
}
