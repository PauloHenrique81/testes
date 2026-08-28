using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using CTVAMIL_2.Models;

namespace CTVAMIL_2.Services
{
    public class LogDMLService
    {
        private readonly string _connectionString;

        public LogDMLService()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["CTV_ConnectionString"].ConnectionString;
        }

        public List<uspLogDML_Regras_Listar_Result> ListarRegras()
        {
            var result = new List<uspLogDML_Regras_Listar_Result>();

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("EXEC uda.usp_LogDML_Regras_Listar", connection))
            {
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        result.Add(new uspLogDML_Regras_Listar_Result
                        {
                            ClaimRuleID = reader.GetInt32(reader.GetOrdinal("ClaimRuleID")),
                            Abbreviation = reader["Abbreviation"] as string
                        });
                    }
                }
            }

            return result;
        }

        public List<uspLogDML_Listar_Result> Listar(
            DateTime? dataProcessamentoInicial,
            DateTime? dataProcessamentoFinal,
            int? claimRuleId,
            int? claimRuleObjectId)
        {
            var result = new List<uspLogDML_Listar_Result>();

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("EXEC uda.usp_LogDML_Listar @DataProcessamentoInicial, @DataProcessamentoFinal, @ClaimRuleId, @ClaimRuleObjectId", connection))
            {
                command.Parameters.Add(CreateDateParameter("@DataProcessamentoInicial", dataProcessamentoInicial));
                command.Parameters.Add(CreateDateParameter("@DataProcessamentoFinal", dataProcessamentoFinal));
                command.Parameters.Add(CreateIntParameter("@ClaimRuleId", claimRuleId));
                command.Parameters.Add(CreateIntParameter("@ClaimRuleObjectId", claimRuleObjectId));

                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        result.Add(MapListarResult(reader));
                    }
                }
            }

            return result;
        }

        public DataTable ListarInseridosParaExportacao(List<long> processLogIds)
        {
            return ExecutarProcedureExportacao("uda.usp_LogDMLInserido", processLogIds);
        }

        public DataTable ListarAlteradosParaExportacao(List<long> processLogIds)
        {
            return ExecutarProcedureExportacao("uda.usp_LogDMLAlterado", processLogIds);
        }

        public DataTable ListarExcluidosParaExportacao(List<long> processLogIds)
        {
            return ExecutarProcedureExportacao("uda.usp_LogDMLExcluido", processLogIds);
        }

        private DataTable ExecutarProcedureExportacao(string procedureName, List<long> processLogIds)
        {
            var ids = processLogIds ?? new List<long>();
            string payload = "{ \"ProcessLogId\": [" + string.Join(",", ids.Select(id => id.ToString())) + "] }";
            var dataTable = new DataTable();

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand("EXEC " + procedureName + " @Payload", connection))
            {
                command.Parameters.Add(new SqlParameter("@Payload", SqlDbType.NVarChar)
                {
                    Value = payload
                });

                using (var adapter = new SqlDataAdapter(command))
                {
                    adapter.Fill(dataTable);
                }
            }

            return dataTable;
        }

        private static SqlParameter CreateIntParameter(string name, int? value)
        {
            return new SqlParameter(name, SqlDbType.Int)
            {
                Value = (object)value ?? DBNull.Value
            };
        }

        private static SqlParameter CreateDateParameter(string name, DateTime? value)
        {
            return new SqlParameter(name, SqlDbType.DateTime)
            {
                Value = value.HasValue ? (object)value.Value.Date : DBNull.Value
            };
        }

        private static uspLogDML_Listar_Result MapListarResult(SqlDataReader reader)
        {
            return new uspLogDML_Listar_Result
            {
                ProcessLogId = Convert.ToInt64(reader["ProcessLogId"]),
                DataProcessamento = reader["DataProcessamento"] as DateTime?,
                Nome = reader["Nome"] as string,
                AliasTabela = reader["AliasTabela"] as string,
                CorTabela = reader["CorTabela"] as string,
                Usuario = reader["Usuario"] as string,
                QuantidadeValidados = reader["QuantidadeValidados"] as int?,
                QuantidadeErros = reader["QuantidadeErros"] as int?,
                QtdeExcluido = reader["QtdeExcluido"] as int?,
                QtdeAlterado = reader["QtdeAlterado"] as int?,
                QtdeInserido = reader["QtdeInserido"] as int?
            };
        }
    }
}
