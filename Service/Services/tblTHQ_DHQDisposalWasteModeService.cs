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
public class tblTHQ_DHQDisposalWasteModeService : ItblTHQ_DHQDisposalWasteModeService
{
private readonly ItblTHQ_DHQDisposalWasteModeRepository _tblTHQ_DHQDisposalWasteModeRepository;
private readonly IUnitofWork _unitOfWork;
public tblTHQ_DHQDisposalWasteModeService(ItblTHQ_DHQDisposalWasteModeRepository objtblTHQ_DHQDisposalWasteModeRepository, IUnitofWork unitOfWork)
{
 _tblTHQ_DHQDisposalWasteModeRepository = objtblTHQ_DHQDisposalWasteModeRepository;
 _unitOfWork = unitOfWork;
}
#region ItblTHQ_DHQDisposalWasteModeService Members
public IEnumerable<tblTHQ_DHQDisposalWasteMode> GettblTHQ_DHQDisposalWasteModes()
{
 return _tblTHQ_DHQDisposalWasteModeRepository.GetAll();
}
public IQueryable<tblTHQ_DHQDisposalWasteMode> GettblTHQ_DHQDisposalWasteModes(Expression<Func<tblTHQ_DHQDisposalWasteMode, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblTHQ_DHQDisposalWasteModeRepository.GetMany(where);
}
public tblTHQ_DHQDisposalWasteMode GettblTHQ_DHQDisposalWasteModeById(int id)
{
 return _tblTHQ_DHQDisposalWasteModeRepository.GetById(id);
}
public void InserttblTHQ_DHQDisposalWasteMode(tblTHQ_DHQDisposalWasteMode objtblTHQ_DHQDisposalWasteMode)
{
_tblTHQ_DHQDisposalWasteModeRepository.Add(objtblTHQ_DHQDisposalWasteMode);
_unitOfWork.Commit();
}
public void InsertBulktblTHQ_DHQDisposalWasteMode(IEnumerable<tblTHQ_DHQDisposalWasteMode> objtblTHQ_DHQDisposalWasteMode)
{
foreach (var item in objtblTHQ_DHQDisposalWasteMode)
{
 _tblTHQ_DHQDisposalWasteModeRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblTHQ_DHQDisposalWasteMode(tblTHQ_DHQDisposalWasteMode objtblTHQ_DHQDisposalWasteMode)
{
   _tblTHQ_DHQDisposalWasteModeRepository.Update(objtblTHQ_DHQDisposalWasteMode);
   _unitOfWork.Commit();
 }
public void DeletetblTHQ_DHQDisposalWasteMode(tblTHQ_DHQDisposalWasteMode objtblTHQ_DHQDisposalWasteMode)
{
    _tblTHQ_DHQDisposalWasteModeRepository.Delete(objtblTHQ_DHQDisposalWasteMode);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblTHQ_DHQDisposalWasteModeRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblTHQ_DHQDisposalWasteModeRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblTHQ_DHQDisposalWasteModeRepository != null)
       {
           _tblTHQ_DHQDisposalWasteModeRepository.Dispose();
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
 ~tblTHQ_DHQDisposalWasteModeService()
 {
     Dispose();
 }
}
}
