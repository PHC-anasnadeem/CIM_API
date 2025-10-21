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
public class tbl_Census_hce_addressService : Itbl_Census_hce_addressService
{
private readonly Itbl_Census_hce_addressRepository _tbl_Census_hce_addressRepository;
private readonly IUnitofWork _unitOfWork;
public tbl_Census_hce_addressService(Itbl_Census_hce_addressRepository objtbl_Census_hce_addressRepository, IUnitofWork unitOfWork)
{
 _tbl_Census_hce_addressRepository = objtbl_Census_hce_addressRepository;
 _unitOfWork = unitOfWork;
}
#region Itbl_Census_hce_addressService Members
public IEnumerable<tbl_Census_hce_address> Gettbl_Census_hce_addresss()
{
 return _tbl_Census_hce_addressRepository.GetAll();
}
public IQueryable<tbl_Census_hce_address> Gettbl_Census_hce_addresss(Expression<Func<tbl_Census_hce_address, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tbl_Census_hce_addressRepository.GetMany(where);
}
public tbl_Census_hce_address Gettbl_Census_hce_addressById(int id)
{
 return _tbl_Census_hce_addressRepository.GetById(id);
}
public void Inserttbl_Census_hce_address(tbl_Census_hce_address objtbl_Census_hce_address)
{
_tbl_Census_hce_addressRepository.Add(objtbl_Census_hce_address);
_unitOfWork.Commit();
}
public void InsertBulktbl_Census_hce_address(IEnumerable<tbl_Census_hce_address> objtbl_Census_hce_address)
{
foreach (var item in objtbl_Census_hce_address)
{
 _tbl_Census_hce_addressRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatetbl_Census_hce_address(tbl_Census_hce_address objtbl_Census_hce_address)
{
   _tbl_Census_hce_addressRepository.Update(objtbl_Census_hce_address);
   _unitOfWork.Commit();
 }
public void Deletetbl_Census_hce_address(tbl_Census_hce_address objtbl_Census_hce_address)
{
    _tbl_Census_hce_addressRepository.Delete(objtbl_Census_hce_address);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tbl_Census_hce_addressRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tbl_Census_hce_addressRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tbl_Census_hce_addressRepository != null)
       {
           _tbl_Census_hce_addressRepository.Dispose();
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
 ~tbl_Census_hce_addressService()
 {
     Dispose();
 }
}
}
