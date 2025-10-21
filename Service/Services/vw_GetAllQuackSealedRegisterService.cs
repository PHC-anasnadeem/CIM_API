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
public class vw_GetAllQuackSealedRegisterService : Ivw_GetAllQuackSealedRegisterService
{
private readonly Ivw_GetAllQuackSealedRegisterRepository _vw_GetAllQuackSealedRegisterRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetAllQuackSealedRegisterService(Ivw_GetAllQuackSealedRegisterRepository objvw_GetAllQuackSealedRegisterRepository, IUnitofWork unitOfWork)
{
 _vw_GetAllQuackSealedRegisterRepository = objvw_GetAllQuackSealedRegisterRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetAllQuackSealedRegisterService Members
public IEnumerable<vw_GetAllQuackSealedRegister> Getvw_GetAllQuackSealedRegisters()
{
 return _vw_GetAllQuackSealedRegisterRepository.GetAll();
}
public IQueryable<vw_GetAllQuackSealedRegister> Getvw_GetAllQuackSealedRegisters(Expression<Func<vw_GetAllQuackSealedRegister, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetAllQuackSealedRegisterRepository.GetMany(where);
}
public vw_GetAllQuackSealedRegister Getvw_GetAllQuackSealedRegisterById(int id)
{
 return _vw_GetAllQuackSealedRegisterRepository.GetById(id);
}
public void Insertvw_GetAllQuackSealedRegister(vw_GetAllQuackSealedRegister objvw_GetAllQuackSealedRegister)
{
_vw_GetAllQuackSealedRegisterRepository.Add(objvw_GetAllQuackSealedRegister);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetAllQuackSealedRegister(IEnumerable<vw_GetAllQuackSealedRegister> objvw_GetAllQuackSealedRegister)
{
foreach (var item in objvw_GetAllQuackSealedRegister)
{
 _vw_GetAllQuackSealedRegisterRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetAllQuackSealedRegister(vw_GetAllQuackSealedRegister objvw_GetAllQuackSealedRegister)
{
   _vw_GetAllQuackSealedRegisterRepository.Update(objvw_GetAllQuackSealedRegister);
   _unitOfWork.Commit();
 }
public void Deletevw_GetAllQuackSealedRegister(vw_GetAllQuackSealedRegister objvw_GetAllQuackSealedRegister)
{
    _vw_GetAllQuackSealedRegisterRepository.Delete(objvw_GetAllQuackSealedRegister);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetAllQuackSealedRegisterRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetAllQuackSealedRegisterRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetAllQuackSealedRegisterRepository != null)
       {
           _vw_GetAllQuackSealedRegisterRepository.Dispose();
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
 ~vw_GetAllQuackSealedRegisterService()
 {
     Dispose();
 }
}
}
