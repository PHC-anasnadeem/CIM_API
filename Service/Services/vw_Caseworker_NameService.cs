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
public class vw_Caseworker_NameService : Ivw_Caseworker_NameService
{
private readonly Ivw_Caseworker_NameRepository _vw_Caseworker_NameRepository;
private readonly IUnitofWork _unitOfWork;
public vw_Caseworker_NameService(Ivw_Caseworker_NameRepository objvw_Caseworker_NameRepository, IUnitofWork unitOfWork)
{
 _vw_Caseworker_NameRepository = objvw_Caseworker_NameRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_Caseworker_NameService Members
public IEnumerable<vw_Caseworker_Name> Getvw_Caseworker_Names()
{
 return _vw_Caseworker_NameRepository.GetAll();
}
public IQueryable<vw_Caseworker_Name> Getvw_Caseworker_Names(Expression<Func<vw_Caseworker_Name, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_Caseworker_NameRepository.GetMany(where);
}
public vw_Caseworker_Name Getvw_Caseworker_NameById(int id)
{
 return _vw_Caseworker_NameRepository.GetById(id);
}
public void Insertvw_Caseworker_Name(vw_Caseworker_Name objvw_Caseworker_Name)
{
_vw_Caseworker_NameRepository.Add(objvw_Caseworker_Name);
_unitOfWork.Commit();
}
public void InsertBulkvw_Caseworker_Name(IEnumerable<vw_Caseworker_Name> objvw_Caseworker_Name)
{
foreach (var item in objvw_Caseworker_Name)
{
 _vw_Caseworker_NameRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_Caseworker_Name(vw_Caseworker_Name objvw_Caseworker_Name)
{
   _vw_Caseworker_NameRepository.Update(objvw_Caseworker_Name);
   _unitOfWork.Commit();
 }
public void Deletevw_Caseworker_Name(vw_Caseworker_Name objvw_Caseworker_Name)
{
    _vw_Caseworker_NameRepository.Delete(objvw_Caseworker_Name);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_Caseworker_NameRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_Caseworker_NameRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_Caseworker_NameRepository != null)
       {
           _vw_Caseworker_NameRepository.Dispose();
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
 ~vw_Caseworker_NameService()
 {
     Dispose();
 }
}
}
