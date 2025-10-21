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
public class tblQuackSealedRegisterService : ItblQuackSealedRegisterService
{
private readonly ItblQuackSealedRegisterRepository _tblQuackSealedRegisterRepository;
private readonly IUnitofWork _unitOfWork;
public tblQuackSealedRegisterService(ItblQuackSealedRegisterRepository objtblQuackSealedRegisterRepository, IUnitofWork unitOfWork)
{
 _tblQuackSealedRegisterRepository = objtblQuackSealedRegisterRepository;
 _unitOfWork = unitOfWork;
}
#region ItblQuackSealedRegisterService Members
public IEnumerable<tblQuackSealedRegister> GettblQuackSealedRegisters()
{
 return _tblQuackSealedRegisterRepository.GetAll();
}
public IQueryable<tblQuackSealedRegister> GettblQuackSealedRegisters(Expression<Func<tblQuackSealedRegister, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblQuackSealedRegisterRepository.GetMany(where);
}
public tblQuackSealedRegister GettblQuackSealedRegisterById(int id)
{
 return _tblQuackSealedRegisterRepository.GetById(id);
}
public void InserttblQuackSealedRegister(tblQuackSealedRegister objtblQuackSealedRegister)
{
_tblQuackSealedRegisterRepository.Add(objtblQuackSealedRegister);
_unitOfWork.Commit();
}
public void InsertBulktblQuackSealedRegister(IEnumerable<tblQuackSealedRegister> objtblQuackSealedRegister)
{
foreach (var item in objtblQuackSealedRegister)
{
 _tblQuackSealedRegisterRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblQuackSealedRegister(tblQuackSealedRegister objtblQuackSealedRegister)
{
   _tblQuackSealedRegisterRepository.Update(objtblQuackSealedRegister);
   _unitOfWork.Commit();
 }
public void DeletetblQuackSealedRegister(tblQuackSealedRegister objtblQuackSealedRegister)
{
    _tblQuackSealedRegisterRepository.Delete(objtblQuackSealedRegister);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblQuackSealedRegisterRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblQuackSealedRegisterRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblQuackSealedRegisterRepository != null)
       {
           _tblQuackSealedRegisterRepository.Dispose();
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
 ~tblQuackSealedRegisterService()
 {
     Dispose();
 }
}
}
