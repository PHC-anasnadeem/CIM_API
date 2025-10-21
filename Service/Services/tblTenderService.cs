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
public class tblTenderService : ItblTenderService
{
private readonly ItblTenderRepository _tblTenderRepository;
private readonly IUnitofWork _unitOfWork;
public tblTenderService(ItblTenderRepository objtblTenderRepository, IUnitofWork unitOfWork)
{
 _tblTenderRepository = objtblTenderRepository;
 _unitOfWork = unitOfWork;
}
#region ItblTenderService Members
public IEnumerable<tblTender> GettblTenders()
{
 return _tblTenderRepository.GetAll();
}
public IQueryable<tblTender> GettblTenders(Expression<Func<tblTender, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblTenderRepository.GetMany(where);
}
public tblTender GettblTenderById(int id)
{
 return _tblTenderRepository.GetById(id);
}
public void InserttblTender(tblTender objtblTender)
{
_tblTenderRepository.Add(objtblTender);
_unitOfWork.Commit();
}
public void InsertBulktblTender(IEnumerable<tblTender> objtblTender)
{
foreach (var item in objtblTender)
{
 _tblTenderRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblTender(tblTender objtblTender)
{
   _tblTenderRepository.Update(objtblTender);
   _unitOfWork.Commit();
 }
public void DeletetblTender(tblTender objtblTender)
{
    _tblTenderRepository.Delete(objtblTender);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblTenderRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblTenderRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblTenderRepository != null)
       {
           _tblTenderRepository.Dispose();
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
 ~tblTenderService()
 {
     Dispose();
 }
}
}
