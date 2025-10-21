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
public class tblBHUInfo_DisposalWasteModeService : ItblBHUInfo_DisposalWasteModeService
{
private readonly ItblBHUInfo_DisposalWasteModeRepository _tblBHUInfo_DisposalWasteModeRepository;
private readonly IUnitofWork _unitOfWork;
public tblBHUInfo_DisposalWasteModeService(ItblBHUInfo_DisposalWasteModeRepository objtblBHUInfo_DisposalWasteModeRepository, IUnitofWork unitOfWork)
{
 _tblBHUInfo_DisposalWasteModeRepository = objtblBHUInfo_DisposalWasteModeRepository;
 _unitOfWork = unitOfWork;
}
#region ItblBHUInfo_DisposalWasteModeService Members
public IEnumerable<tblBHUInfo_DisposalWasteMode> GettblBHUInfo_DisposalWasteModes()
{
 return _tblBHUInfo_DisposalWasteModeRepository.GetAll();
}
public IQueryable<tblBHUInfo_DisposalWasteMode> GettblBHUInfo_DisposalWasteModes(Expression<Func<tblBHUInfo_DisposalWasteMode, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblBHUInfo_DisposalWasteModeRepository.GetMany(where);
}
public tblBHUInfo_DisposalWasteMode GettblBHUInfo_DisposalWasteModeById(int id)
{
 return _tblBHUInfo_DisposalWasteModeRepository.GetById(id);
}
public void InserttblBHUInfo_DisposalWasteMode(tblBHUInfo_DisposalWasteMode objtblBHUInfo_DisposalWasteMode)
{
_tblBHUInfo_DisposalWasteModeRepository.Add(objtblBHUInfo_DisposalWasteMode);
_unitOfWork.Commit();
}
public void InsertBulktblBHUInfo_DisposalWasteMode(IEnumerable<tblBHUInfo_DisposalWasteMode> objtblBHUInfo_DisposalWasteMode)
{
foreach (var item in objtblBHUInfo_DisposalWasteMode)
{
 _tblBHUInfo_DisposalWasteModeRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblBHUInfo_DisposalWasteMode(tblBHUInfo_DisposalWasteMode objtblBHUInfo_DisposalWasteMode)
{
   _tblBHUInfo_DisposalWasteModeRepository.Update(objtblBHUInfo_DisposalWasteMode);
   _unitOfWork.Commit();
 }
public void DeletetblBHUInfo_DisposalWasteMode(tblBHUInfo_DisposalWasteMode objtblBHUInfo_DisposalWasteMode)
{
    _tblBHUInfo_DisposalWasteModeRepository.Delete(objtblBHUInfo_DisposalWasteMode);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblBHUInfo_DisposalWasteModeRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblBHUInfo_DisposalWasteModeRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblBHUInfo_DisposalWasteModeRepository != null)
       {
           _tblBHUInfo_DisposalWasteModeRepository.Dispose();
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
 ~tblBHUInfo_DisposalWasteModeService()
 {
     Dispose();
 }
}
}
