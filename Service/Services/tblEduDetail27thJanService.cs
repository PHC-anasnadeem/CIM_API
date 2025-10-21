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
public class tblEduDetail27thJanService : ItblEduDetail27thJanService
{
private readonly ItblEduDetail27thJanRepository _tblEduDetail27thJanRepository;
private readonly IUnitofWork _unitOfWork;
public tblEduDetail27thJanService(ItblEduDetail27thJanRepository objtblEduDetail27thJanRepository, IUnitofWork unitOfWork)
{
 _tblEduDetail27thJanRepository = objtblEduDetail27thJanRepository;
 _unitOfWork = unitOfWork;
}
#region ItblEduDetail27thJanService Members
public IEnumerable<tblEduDetail27thJan> GettblEduDetail27thJans()
{
 return _tblEduDetail27thJanRepository.GetAll();
}
public IQueryable<tblEduDetail27thJan> GettblEduDetail27thJans(Expression<Func<tblEduDetail27thJan, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblEduDetail27thJanRepository.GetMany(where);
}
public tblEduDetail27thJan GettblEduDetail27thJanById(int id)
{
 return _tblEduDetail27thJanRepository.GetById(id);
}
public void InserttblEduDetail27thJan(tblEduDetail27thJan objtblEduDetail27thJan)
{
_tblEduDetail27thJanRepository.Add(objtblEduDetail27thJan);
_unitOfWork.Commit();
}
public void InsertBulktblEduDetail27thJan(IEnumerable<tblEduDetail27thJan> objtblEduDetail27thJan)
{
foreach (var item in objtblEduDetail27thJan)
{
 _tblEduDetail27thJanRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblEduDetail27thJan(tblEduDetail27thJan objtblEduDetail27thJan)
{
   _tblEduDetail27thJanRepository.Update(objtblEduDetail27thJan);
   _unitOfWork.Commit();
 }
public void DeletetblEduDetail27thJan(tblEduDetail27thJan objtblEduDetail27thJan)
{
    _tblEduDetail27thJanRepository.Delete(objtblEduDetail27thJan);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblEduDetail27thJanRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblEduDetail27thJanRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblEduDetail27thJanRepository != null)
       {
           _tblEduDetail27thJanRepository.Dispose();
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
 ~tblEduDetail27thJanService()
 {
     Dispose();
 }
}
}
