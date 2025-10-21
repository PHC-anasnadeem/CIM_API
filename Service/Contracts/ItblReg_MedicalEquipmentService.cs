using System;
using System.Collections.Generic;
using DataAccess.BLL;
using System.Collections;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Linq.Expressions;
using System.Linq;
namespace Service.Contracts
{
public interface ItblReg_MedicalEquipmentService : IDisposable
{
 IEnumerable<tblReg_MedicalEquipment> GettblReg_MedicalEquipments();
IQueryable<tblReg_MedicalEquipment> GettblReg_MedicalEquipments(Expression<Func<tblReg_MedicalEquipment, bool>> where);
tblReg_MedicalEquipment GettblReg_MedicalEquipmentById(int id);
void InserttblReg_MedicalEquipment(tblReg_MedicalEquipment objtblReg_MedicalEquipment);
void InsertBulktblReg_MedicalEquipment(IEnumerable<tblReg_MedicalEquipment> objtblReg_MedicalEquipment);
void UpdatetblReg_MedicalEquipment(tblReg_MedicalEquipment objtblReg_MedicalEquipment);
void DeletetblReg_MedicalEquipment(tblReg_MedicalEquipment objtblReg_MedicalEquipment);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
