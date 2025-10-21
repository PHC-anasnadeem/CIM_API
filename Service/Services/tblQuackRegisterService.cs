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
public class tblQuackRegisterService : ItblQuackRegisterService
{
private readonly ItblQuackRegisterRepository _tblQuackRegisterRepository;
private readonly IUnitofWork _unitOfWork;
public tblQuackRegisterService(ItblQuackRegisterRepository objtblQuackRegisterRepository, IUnitofWork unitOfWork)
{
 _tblQuackRegisterRepository = objtblQuackRegisterRepository;
 _unitOfWork = unitOfWork;
}
#region ItblQuackRegisterService Members
public IEnumerable<tblQuackRegister> GettblQuackRegisters()
{
 return _tblQuackRegisterRepository.GetAll();
}
public IQueryable<tblQuackRegister> GettblQuackRegisters(Expression<Func<tblQuackRegister, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblQuackRegisterRepository.GetMany(where);
}
public tblQuackRegister GettblQuackRegisterById(int id)
{
 return _tblQuackRegisterRepository.GetById(id);
}
public void InserttblQuackRegister(tblQuackRegister objtblQuackRegister)
{
_tblQuackRegisterRepository.Add(objtblQuackRegister);
_unitOfWork.Commit();
}
public void InsertBulktblQuackRegister(IEnumerable<tblQuackRegister> objtblQuackRegister)
{
foreach (var item in objtblQuackRegister)
{
 _tblQuackRegisterRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblQuackRegister(tblQuackRegister objtblQuackRegister)
{
   _tblQuackRegisterRepository.Update(objtblQuackRegister);
   _unitOfWork.Commit();
 }
public void DeletetblQuackRegister(tblQuackRegister objtblQuackRegister)
{
    _tblQuackRegisterRepository.Delete(objtblQuackRegister);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblQuackRegisterRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblQuackRegisterRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblQuackRegisterRepository != null)
       {
           _tblQuackRegisterRepository.Dispose();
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
 ~tblQuackRegisterService()
 {
     Dispose();
 }
}
}
