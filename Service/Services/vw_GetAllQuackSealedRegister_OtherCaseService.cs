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
public class vw_GetAllQuackSealedRegister_OtherCaseService : Ivw_GetAllQuackSealedRegister_OtherCaseService
{
private readonly Ivw_GetAllQuackSealedRegister_OtherCaseRepository _vw_GetAllQuackSealedRegister_OtherCaseRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetAllQuackSealedRegister_OtherCaseService(Ivw_GetAllQuackSealedRegister_OtherCaseRepository objvw_GetAllQuackSealedRegister_OtherCaseRepository, IUnitofWork unitOfWork)
{
 _vw_GetAllQuackSealedRegister_OtherCaseRepository = objvw_GetAllQuackSealedRegister_OtherCaseRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetAllQuackSealedRegister_OtherCaseService Members
public IEnumerable<vw_GetAllQuackSealedRegister_OtherCase> Getvw_GetAllQuackSealedRegister_OtherCases()
{
 return _vw_GetAllQuackSealedRegister_OtherCaseRepository.GetAll();
}
public IQueryable<vw_GetAllQuackSealedRegister_OtherCase> Getvw_GetAllQuackSealedRegister_OtherCases(Expression<Func<vw_GetAllQuackSealedRegister_OtherCase, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetAllQuackSealedRegister_OtherCaseRepository.GetMany(where);
}
public vw_GetAllQuackSealedRegister_OtherCase Getvw_GetAllQuackSealedRegister_OtherCaseById(int id)
{
 return _vw_GetAllQuackSealedRegister_OtherCaseRepository.GetById(id);
}
public void Insertvw_GetAllQuackSealedRegister_OtherCase(vw_GetAllQuackSealedRegister_OtherCase objvw_GetAllQuackSealedRegister_OtherCase)
{
_vw_GetAllQuackSealedRegister_OtherCaseRepository.Add(objvw_GetAllQuackSealedRegister_OtherCase);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetAllQuackSealedRegister_OtherCase(IEnumerable<vw_GetAllQuackSealedRegister_OtherCase> objvw_GetAllQuackSealedRegister_OtherCase)
{
foreach (var item in objvw_GetAllQuackSealedRegister_OtherCase)
{
 _vw_GetAllQuackSealedRegister_OtherCaseRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetAllQuackSealedRegister_OtherCase(vw_GetAllQuackSealedRegister_OtherCase objvw_GetAllQuackSealedRegister_OtherCase)
{
   _vw_GetAllQuackSealedRegister_OtherCaseRepository.Update(objvw_GetAllQuackSealedRegister_OtherCase);
   _unitOfWork.Commit();
 }
public void Deletevw_GetAllQuackSealedRegister_OtherCase(vw_GetAllQuackSealedRegister_OtherCase objvw_GetAllQuackSealedRegister_OtherCase)
{
    _vw_GetAllQuackSealedRegister_OtherCaseRepository.Delete(objvw_GetAllQuackSealedRegister_OtherCase);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetAllQuackSealedRegister_OtherCaseRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetAllQuackSealedRegister_OtherCaseRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetAllQuackSealedRegister_OtherCaseRepository != null)
       {
           _vw_GetAllQuackSealedRegister_OtherCaseRepository.Dispose();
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
 ~vw_GetAllQuackSealedRegister_OtherCaseService()
 {
     Dispose();
 }
}
}
