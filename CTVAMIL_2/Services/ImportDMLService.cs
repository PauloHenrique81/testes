using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using OfficeOpenXml; // Para EPPlus
using System.Data;
using System.Data.OleDb;
using Aspose.Cells;
using Newtonsoft.Json;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.Helpers;
using System.Text.RegularExpressions;
using System.Text;
using Telerik.Windows.Documents.Spreadsheet.Model;
using Worksheet = Aspose.Cells.Worksheet;
using Cells = Aspose.Cells.Cells;
using Workbook = Aspose.Cells.Workbook;
using System.IO.Packaging;
using Telerik.Windows.Documents.Spreadsheet.Expressions.Functions;
using Convert = System.Convert;

namespace CTVAMIL_2.Services
{
    //Publicação: 16/04/2026  09:00
    public class ImportDMLService
    {
        DataTable dtdev = new DataTable("dataTableAbaAcaoDev");
        Workbook workbook;
        Workbook workbooklst_Exclusao;
        bool validarExecuteManual;
        public string path = @"C:\Users\Public\PlanilhaModeloDML_SobreptussException.xlsx";

        public static bool ValidCampoNomeProcedureView;
        public static string ValidCampoProcedureViewErro;

        public string FormatarNomeAbaExcel(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
                return "Planilha1";

            string resultado = nome.Trim();
            char[] invalidos = new[] { '\\', '/', '?', '*', '[', ']', ':' };
            foreach (char c in invalidos)
                resultado = resultado.Replace(c.ToString(), "");

            if (resultado.Length > 31)
                resultado = resultado.Substring(0, 31);

            return string.IsNullOrWhiteSpace(resultado) ? "Planilha1" : resultado;
        }

        private void RemoverAbasExtras(Workbook workbook)
        {
            if (workbook == null || workbook.Worksheets.Count == 0)
                return;

            Worksheet abaPrincipal = null;
            foreach (Worksheet sheet in workbook.Worksheets)
            {
                if (sheet.Name != "Evaluation Warning")
                {
                    abaPrincipal = sheet;
                    break;
                }
            }

            if (abaPrincipal == null)
                abaPrincipal = workbook.Worksheets[0];

            for (int i = workbook.Worksheets.Count - 1; i >= 0; i--)
            {
                if (workbook.Worksheets[i] != abaPrincipal)
                    workbook.Worksheets.RemoveAt(i);
            }
        }

        public string[] ObterColunasModeloDML(string connectionString, string claimRuleObjectId)
        {
            string selectQueryMapping = "SELECT * FROM uda.ClaimRuleColumnMapping where ClaimRuleObjectId=" + claimRuleObjectId + " order by Ordem";
            return ListarColunasModeloDML(connectionString, selectQueryMapping);
        }

        private string[] ListarColunasModeloDML(string connectionString, string selectQuery)
        {
            DataTable dtClaimRuleColumnMapping = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(selectQuery, connection))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        connection.Open();
                        adapter.Fill(dtClaimRuleColumnMapping);
                    }
                }
            }

            string[] lstCol = new string[dtClaimRuleColumnMapping.Rows.Count];
            int col = 0;
            foreach (DataRow row in dtClaimRuleColumnMapping.Rows)
            {
                lstCol[col] = row["NomeColunaExcel"].ToString();
                col++;
            }

            return lstCol;
        }

        public Worksheet ConectaExcel(string paramArqPath,string nomAba)
        {
       
            workbook = new Workbook(paramArqPath);

            Worksheet worksheet1 = workbook.Worksheets[nomAba];

            return worksheet1;
        }

        public Workbook CriarPlanilhaModelo(int _totalcoluns, string[] LstColParam,string NomArqOficial)
        {
            //string path = @"C:\Users\Public\PlanilhaModeloDML.xlsx";

            // Em um Controller
            string caminhoDaAplicacao = HttpContext.Current.Server.MapPath("~");

            string pathResult_ = (caminhoDaAplicacao + "Content\\"+ NomArqOficial + "").ToString();

            string final = pathResult_.Replace(@"\\", @"\");
         
            if (File.Exists(final))
            {
                File.Delete(final);
            }
            
            // Crie uma instância da classe Workbook
            Workbook workbook = new Workbook();

            // Acesse a primeira planilha da pasta de trabalho
            Worksheet worksheet = workbook.Worksheets[0];

            // Crie um novo objeto Style.
            Aspose.Cells.Style style = workbook.CreateStyle();

            // Defina a propriedade IsBold da fonte como true.
            style.Font.IsBold = true;

            // Acesse a propriedade Font e defina IsBold como true
            // Crie um objeto StyleFlag para garantir que apenas o formato da fonte seja atualizado.
            StyleFlag flag = new StyleFlag();
            flag.Font = true;

            // Aplique o estilo a todas as células da planilha.
            worksheet.Cells.ApplyStyle(style, flag);

            for (int lin = 0;lin< LstColParam.Length;lin++)
            {

                if (LstColParam[lin] != null)
                {
                    worksheet.Cells[0, lin].Value = LstColParam[lin];
                }

            }
            RemoverAbasExtras(workbook);

            return workbook;
        }
        public Workbook CriarPlanilhaExpArquivosImportados(int _totalcoluns, string[] LstColParam, string NomArqOficial, DataTable listaDadosViewParam)
        {
            try
            {

                // Em um Controller
                string caminhoDaAplicacao = HttpContext.Current.Server.MapPath("~");

                string pathResult_ = (caminhoDaAplicacao + "Content\\" + NomArqOficial + "").ToString();

                string final = pathResult_.Replace(@"\\", @"\");

                if (File.Exists(final))
                {
                    File.Delete(final);
                }

                // Crie uma instância da classe Workbook
                Workbook workbook = new Workbook();

                // Acesse a primeira planilha da pasta de trabalho
                Worksheet worksheet = workbook.Worksheets[0];

                // Crie um novo objeto Style.
                Aspose.Cells.Style style = workbook.CreateStyle();

                // Defina a propriedade IsBold da fonte como true.
                style.Font.IsBold = true;

                // Acesse a propriedade Font e defina IsBold como true
                // Crie um objeto StyleFlag para garantir que apenas o formato da fonte seja atualizado.
                StyleFlag flag = new StyleFlag();
                flag.Font = true;

                // Aplique o estilo a todas as células da planilha.
                worksheet.Cells.ApplyStyle(style, flag);

                for (int lin = 0; lin < LstColParam.Length; lin++)
                {

                    if (LstColParam[lin] != null)
                    {
                        worksheet.Cells[0, lin].Value = LstColParam[lin];
                    }

                }

                //Ler cada LINHA tabela cadastrada 
                for (int lin = 0; lin < LstColParam.Length; lin++)
                {

                    int linhaDados = 1;
                    foreach (DataRow row in listaDadosViewParam.Rows)
                    {

                        string teste = row[LstColParam[lin]].ToString();

                        int teste1 = lin;
                        //Acessa os campos da tabela Cadastrada
                        worksheet.Cells[linhaDados, lin].Value = row[LstColParam[lin]].ToString();
                        linhaDados++;

                    }
                }

                RemoverAbasExtras(workbook);

                return workbook;
            }
            catch (Exception ex)
            {
                return null;

            }

                
        }
        public Workbook SelecionaCAMPOSExportadosArquivo(string connectionString, DataTable listaDadosView, string NomArqOficial)
        {

            DataTable dtClaimRuleColumnMapping = new DataTable();

            Workbook _workbook = new Workbook();
            
                        try
                        {
                          
                            int total = listaDadosView.Columns.Count;
                            string[] LstCol = new string[total];
                            //Ler cada coluna da lista
                            int col = 0;

                            //Ler cada LINHA tabela cadastrada 
                            //foreach (DataRow row in listaDadosView.Rows)
                            //{
                            //    //Acessa os campos da tabela Cadastrada
                            //    LstCol[col] = row["NomeColunaExcel"].ToString();
                            //    col++;

                            //}
                            foreach (DataColumn coluna in listaDadosView.Columns)
                            {
                              
                                LstCol[col] = coluna.ColumnName.ToString();
                                col++;
                            }

                            _workbook = CriarPlanilhaExpArquivosImportados(total, LstCol, NomArqOficial, listaDadosView);

                        }

                        catch (SqlException ex)
                        {
                            // Handle SQL-specific exceptions
                            Console.WriteLine("SQL Error: " + ex.Message);
                        }
                        catch (Exception ex)
                        {
                            // Handle general exceptions
                            Console.WriteLine("Error: " + ex.Message);
                        }
  

            //return dtClaimRuleColumnMapping;
            return _workbook;
        }

        public Workbook SelecionaCAMPOSTabelaDMLEXCEL(string connectionString, string selectQuery, string NomArqOficial)
        {
            Workbook _workbook = new Workbook();
            try
            {
                string[] lstCol = ListarColunasModeloDML(connectionString, selectQuery);
                _workbook = CriarPlanilhaModelo(lstCol.Length, lstCol, NomArqOficial);
            }
            catch (SqlException ex)
            {
                Console.WriteLine("SQL Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            return _workbook;
        }
        public DataTable SelecionaCAMPOSTabelaDML(string connectionString, string selectQuery)
        {
            DataTable dtClaimRuleColumnMapping = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(selectQuery, connection))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        try
                        {
                            connection.Open();
                            adapter.Fill(dtClaimRuleColumnMapping);
                            int total = dtClaimRuleColumnMapping.Rows.Count;
                            string[] LstCol = new string[total];
                            //Ler cada coluna da lista
                            //Itera sobre a coleção de colunas e exibe o nome de cada uma
                            int col = 0;
                            
                            //Ler cada LINHA tabela cadastrada 
                            foreach (DataRow row in dtClaimRuleColumnMapping.Rows)
                            {
                                //Acessa os campos da tabela Cadastrada
                                LstCol[col] = row["NomeColunaBanco"].ToString();
                                col++;

                            }
                            // Verifica o estado da conexão (opcional)
                            if (connection.State == System.Data.ConnectionState.Open)
                            {
                                connection.Dispose();
                            }
                        }

                        catch (SqlException ex)
                        {
                            // Handle SQL-specific exceptions
                            Console.WriteLine("SQL Error: " + ex.Message);
                        }
                        catch (Exception ex)
                        {
                            // Handle general exceptions
                            Console.WriteLine("Error: " + ex.Message);
                        }
                    }
                }
            }

            return dtClaimRuleColumnMapping;
        }
        public string RetornaClaimRuleIDV3(string nomRegraDesc, string connectionStringParam,string ClaimRuleObjectId)
        {

            DataTable dataTable = new DataTable();
            string selectQuery = " SELECT ClaimRuleID FROM uda.ClaimRuleObject where ClaimRuleObjectId = " + ClaimRuleObjectId.Trim() ;
            using (SqlConnection connection = new SqlConnection(connectionStringParam))
            {
                using (SqlCommand command = new SqlCommand(selectQuery, connection))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        try
                        {
                            connection.Open();
                            adapter.Fill(dataTable);
                            if (connection.State == System.Data.ConnectionState.Open)
                            {
                                connection.Dispose();
                            }
                            return dataTable.Rows[0]["ClaimRuleID"].ToString();
                            ;

                        }
                        catch (Exception ex)
                        {
                            string erro  = ex.Message;
                        }
                    }
                }
            }
            return "";

        }
        public string RetornaClaimRuleIDV2(string nomRegraDesc, string connectionStringParam)
        {

            DataTable dataTable = new DataTable();
            string selectQuery = " SELECT ClaimRuleID FROM uda.ClaimRuleObject where ClaimRuleObjectId = '" + nomRegraDesc.Trim() + "'";
            using (SqlConnection connection = new SqlConnection(connectionStringParam))
            {
                using (SqlCommand command = new SqlCommand(selectQuery, connection))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        try
                        {
                            connection.Open();
                            adapter.Fill(dataTable);
                            if (connection.State == System.Data.ConnectionState.Open)
                            {
                                connection.Dispose();
                            }
                            return dataTable.Rows[0]["ClaimRuleID"].ToString();
                            ;

                        }
                        catch
                        {

                        }
                    }
                }
            }
            return "";

        }
        public string RetornaClaimRuleID(string nomRegraDesc,string connectionStringParam)
        {

            DataTable dataTable = new DataTable();
            string selectQuery = " SELECT ClaimRuleID FROM uda.ClaimRule where Abbreviation = '"+ nomRegraDesc.Trim() + "'";
            using (SqlConnection connection = new SqlConnection(connectionStringParam))
            {
                using (SqlCommand command = new SqlCommand(selectQuery, connection))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        try
                        {
                            connection.Open();
                            adapter.Fill(dataTable);
                            if (connection.State == System.Data.ConnectionState.Open)
                            {
                                connection.Dispose();
                            }
                            return dataTable.Rows[0]["ClaimRuleID"].ToString();
                            ;

                        }
                        catch 
                        {

                        }
                    }
                }
            }
            return "";

        }

        public Workbook SelecionaDadosExportacao(string connectionString, string selectQuery, string ClaimRuleID, string NomeRegraParam, int IMPORTDML, string ClaimRuleObjectId, string NomArqOficialParam)
        {
            Workbook wb = new Workbook();
            //Seleciona tabela ClaimRuleID
            string ClaimRuleID_vl = RetornaClaimRuleIDV3(NomeRegraParam, connectionString, ClaimRuleObjectId);


            DataTable dataTable = new DataTable();
            DataTable dtClaimRuleColumnMapping = new DataTable();


            //VEM DO FRONT - PROD
            selectQuery = " SELECT * FROM uda.ClaimRuleObject where ClaimRuleObjectId=" + ClaimRuleObjectId + " AND ClaimRuleID=" + ClaimRuleID_vl;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(selectQuery, connection))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        try
                        {
                            connection.Open();
                            adapter.Fill(dataTable);

                            //VEM DO FRONT - PROD
                            string selectQueryMapping = "SELECT * FROM uda.ClaimRuleColumnMapping  where ClaimRuleObjectId=" + ClaimRuleObjectId + " order by Ordem";

                            if (connection.State == System.Data.ConnectionState.Open)
                            {
                                connection.Dispose();
                            }

                            if (IMPORTDML == 0)
                            {

                                wb = SelecionaCAMPOSTabelaDMLEXCEL(connectionString, selectQueryMapping, NomArqOficialParam);
                            }
                            else
                            {
                                dataTable = SelecionaCAMPOSTabelaDML(connectionString, selectQueryMapping);

                            }

                        }
                        catch (SqlException ex)
                        {
                            // Handle SQL-specific exceptions
                            Console.WriteLine("SQL Error: " + ex.Message);
                        }
                        catch (Exception ex)
                        {
                            // Handle general exceptions
                            Console.WriteLine("Error: " + ex.Message);
                        }
                    }
                }
            }
            return wb;
        }

        public DataTable ObterDadosArquivoImportadoParaExportacao(string connectionString, string claimRuleObjectId, string nomeRegra)
        {
            ValidCampoNomeProcedureView = false;
            DataTable dadosExportacao = null;
            string claimRuleId = RetornaClaimRuleIDV3(nomeRegra, connectionString, claimRuleObjectId);
            string selectQuery = " SELECT * FROM [uda].[VW_ClaimRuleObject] where ClaimRuleObjectId=" + claimRuleObjectId + " AND ClaimRuleID=" + claimRuleId;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(selectQuery, connection))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        try
                        {
                            connection.Open();
                            DataTable dataTable = new DataTable();
                            adapter.Fill(dataTable);
                            if (dataTable != null && dataTable.Rows.Count > 0)
                            {
                                string nomeProcedure = dataTable.Rows[0]["NomeProcedureExport"].ToString();
                                if (!string.IsNullOrEmpty(nomeProcedure))
                                {
                                    dadosExportacao = ExecutarProcedureExportar(connectionString, nomeProcedure, "", "", claimRuleObjectId);
                                }
                                else
                                {
                                    ValidCampoNomeProcedureView = true;
                                    ValidCampoProcedureViewErro = "Rotina de exportação não configurada.Favor procurar um analista do time do CTV.";
                                }
                            }
                        }
                        catch (SqlException ex)
                        {
                            Console.WriteLine("SQL Error: " + ex.Message);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Error: " + ex.Message);
                        }
                    }
                }
            }

            return dadosExportacao;
        }

        public Workbook SelecionaViewExportar(string connectionString, string selectQuery, string ClaimRuleID, string NomeRegraParam, int IMPORTDML, string ClaimRuleObjectId, string NomArqOficialParam)
        {
            Workbook wb = new Workbook();
            DataTable dados = ObterDadosArquivoImportadoParaExportacao(connectionString, ClaimRuleObjectId, NomeRegraParam);
            if (!ValidCampoNomeProcedureView && dados != null)
            {
                wb = SelecionaCAMPOSExportadosArquivo(connectionString, dados, NomArqOficialParam);
            }
            return wb;
        }

        public Workbook SelecionaTabelaModeloDML(string connectionString, string selectQuery,string ClaimRuleID, string NomeRegraParam, int IMPORTDML,string ClaimRuleObjectId,string NomArqOficialParam)
        {
            Workbook wb = new Workbook();
            //Seleciona tabela ClaimRuleID
            string ClaimRuleID_vl = RetornaClaimRuleIDV3(NomeRegraParam, connectionString, ClaimRuleObjectId);
            

            DataTable dataTable = new DataTable();
            DataTable dtClaimRuleColumnMapping = new DataTable();

            
            //VEM DO FRONT - PROD
            selectQuery= " SELECT * FROM [uda].[VW_ClaimRuleObject] where ClaimRuleObjectId=" + ClaimRuleObjectId + " AND ClaimRuleID="+ ClaimRuleID_vl;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(selectQuery, connection))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        try
                        {
                            connection.Open();
                            adapter.Fill(dataTable);

                            //VEM DO FRONT - PROD
                            string selectQueryMapping = "SELECT * FROM uda.ClaimRuleColumnMapping  where ClaimRuleObjectId="+ ClaimRuleObjectId + " order by Ordem";

                            if (connection.State == System.Data.ConnectionState.Open)
                            {
                                connection.Dispose();
                            }

                            if (IMPORTDML==0)
                            {
                              
                                wb= SelecionaCAMPOSTabelaDMLEXCEL(connectionString, selectQueryMapping, NomArqOficialParam);
                            }
                            else
                            {
                                dataTable=SelecionaCAMPOSTabelaDML(connectionString, selectQueryMapping);

                            }

                        }
                        catch (SqlException ex)
                        {
                            // Handle SQL-specific exceptions
                            Console.WriteLine("SQL Error: " + ex.Message);
                        }
                        catch (Exception ex)
                        {
                            // Handle general exceptions
                            Console.WriteLine("Error: " + ex.Message);
                        }
                    }
                }
            }
            return wb;
        }


        public DataTable ExecutarProcedureExportar(string connectionString, string nomeProcedure,
                string nomeParametro1,  string ProcesslogidExecParam2, string ClaimRuleObjectIdParametro)
        {
            string erro_log_debug = string.Empty;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(nomeProcedure, connection))
                {
                    // Garantir que o comando será executado como stored procedure
                    command.CommandType = CommandType.StoredProcedure;
                    // Aumentar timeout para procedures que demoram mais (em segundos). 0 = infinito.
                    command.CommandTimeout = 600;

                    DataTable dataTable = new DataTable();

                    SqlParameter ClaimRuleObjectId = new SqlParameter("@ClaimRuleObjectId", ClaimRuleObjectIdParametro);

                    command.Parameters.Add(ClaimRuleObjectId);
                 
                    // Abre a conexão e executa o comando
                    connection.Open();

                    try
                    {
                       
                            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                            {

                                adapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                                adapter.Fill(dataTable);

                            }

                        
                    }
                    catch (Exception ex)
                    {
                        erro_log_debug = ex.Message;
                    }

                    string StatusRetorno = string.Empty;
                    if (erro_log_debug != "")
                    {
                        DataTable tabela = new DataTable("ErroException");

                        tabela.Columns.Add("StatusRetornoErro", typeof(string));
                        tabela.Columns.Add("DescErro", typeof(string));
                        tabela.Rows.Add("ErroException", erro_log_debug);

                        dataTable = tabela;
                    }
                    else
                    {
                        StatusRetorno = "Sucesso_OK";
                    }
                    if (connection != null && connection.State == ConnectionState.Open)
                    {
                        connection.Close();
                    }
                    return dataTable;


                }
            }
        }

        public DataTable ExecutarProcedure(string connectionString, string nomeProcedure, 
            string nomeParametro1, object valorParametro1, int SelEstructOUExecuteDMLParam,
            int ClaimRuleObjectId,string UsuarioLogadoParam,string ProcesslogidExecParam2)
        {
            string erro_log_debug = string.Empty;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(nomeProcedure, connection))
                {
                    DataTable dataTable = new DataTable();

                    //GERAR O JSON EM ARQUIVO APENAS PARA TESTE
                    //string caminhoArquivo = @"C:\Users\Public\json_aba_acao_excel_teste_extracao.json";
                    //valorParametro1.stringify(jsonStringAbaAcao, null, 4);
                    //File.WriteAllText(caminhoArquivo, valorParametro1.ToString());

                    //Botao validar Estrutura
                    //Teste enquanto não é terminado o chamado para Processar
                    if (SelEstructOUExecuteDMLParam==1)
                    {
                        if (valorParametro1.ToString().Contains("["))
                        {
                            valorParametro1=valorParametro1.ToString();
                        }
                        else
                        {
                            valorParametro1  =  "[" + valorParametro1 + "]";
                        }
                        SqlParameter Json = new SqlParameter(nomeParametro1, valorParametro1);
                        SqlParameter ClaimRuleObjectIdParam = new SqlParameter("@ClaimRuleObjectId", ClaimRuleObjectId);
                        SqlParameter Usuario = new SqlParameter("@UserDetailID", UsuarioLogadoParam);
                        command.Parameters.Add(Json);
                        command.Parameters.Add(ClaimRuleObjectIdParam);
                        command.Parameters.Add(Usuario);

                    }
                    else //Botao Execute DML
                    {
                       
                        SqlParameter ProcessLogId = new SqlParameter("@ProcessLogId", ProcesslogidExecParam2);

                        command.Parameters.Add(ProcessLogId);
                    }
                    // Abre a conexão e executa o comando
                    connection.Open();

                    try
                    {
                        if (SelEstructOUExecuteDMLParam == 1)
                        {

                            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                            {
                               
                                adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                                                                
                                adapter.Fill(dataTable);
                                                       
                            }
                 
                        }
                        else
                        {
                            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                            {
                           
                                adapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                                adapter.Fill(dataTable);
     
                            }
                         
                        }
                    }
                    catch(Exception ex)
                    { 
                          erro_log_debug = ex.Message;
                    }

                    string StatusRetorno=string.Empty;
                    if (erro_log_debug != "")
                    {
                        DataTable tabela = new DataTable("ErroException");

                        tabela.Columns.Add("StatusRetornoErro", typeof(string));
                        tabela.Columns.Add("DescErro", typeof(string));
                        tabela.Rows.Add("ErroException", erro_log_debug);

                        dataTable = tabela;
                    }
                    else
                    {
                        if (SelEstructOUExecuteDMLParam == 1)
                        {
                            StatusRetorno = dataTable.Rows[0]["StatusRetorno"].ToString();
                        }
                        else
                        {
                            StatusRetorno = dataTable.Rows[0]["Status"].ToString();

                        }
                    }
                    if (connection!=null && connection.State==ConnectionState.Open)
                    {
                        connection.Close();
                    }
                    return dataTable;
                   

                }
            }
        }
        public DataTable ConvertAllColumnsToString(DataTable originalTable)
        {
            DataTable newTable = new DataTable();

            // 1. Adicionar colunas do tipo string ao novo DataTable
            foreach (DataColumn originalCol in originalTable.Columns)
            {
                newTable.Columns.Add(originalCol.ColumnName, typeof(string));
            }

            // 2. Copiar os dados e converter para string
            foreach (DataRow originalRow in originalTable.Rows)
            {
                DataRow newRow = newTable.NewRow();

                foreach (DataColumn originalCol in originalTable.Columns)
                {
                    // Converte o valor da célula para string usando ToString()
                    // Trata DBNull.Value para evitar exceções, se necessário
                    newRow[originalCol.ColumnName] = originalRow[originalCol.ColumnName] != DBNull.Value
                                                        ? originalRow[originalCol.ColumnName].ToString()
                                                        : (object)DBNull.Value;
                }

                newTable.Rows.Add(newRow);
            }

            return newTable;
        }

        public string RetornoNomeProcedure(string connectionString,string ClaimRuleObjectId,string ClaimRuleID_vl)
        {
            string selectQuery = " SELECT NomeProcedure FROM uda.ClaimRuleObject where ClaimRuleObjectId=" + ClaimRuleObjectId + " AND ClaimRuleID=" + ClaimRuleID_vl;

            DataTable dataTable = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(selectQuery, connection))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        try
                        {
                            connection.Open();
                            adapter.Fill(dataTable);

                            //VEM DO FRONT - PROD
                            string selectQueryMapping = "SELECT * FROM uda.ClaimRuleColumnMapping  where ClaimRuleObjectId=" + ClaimRuleObjectId + " order by Ordem";

                            string result = dataTable.Rows[0]["NomeProcedure"].ToString();
                            if (connection.State == System.Data.ConnectionState.Open)
                            {
                                connection.Dispose();
                            }

                            return result;
                        }
                        catch (Exception ex)
                        {

                            return "";
                        }
                    }
                }
            }

        }

        public bool ExecuteManualExcel(Worksheet worksheet,Cells cells)
        {

            try
            {
                dtdev.Rows.Clear();
                dtdev.Columns.Clear();

                int totalColunas = cells.MaxDataColumn + 1;

                for (int i = 0; i <= cells.MaxDataRow; i++)
                {
                    if (i == 0)
                    {
                        for (int j = 0; j < totalColunas; j++)
                        {
                            object nomeColuna = cells[i, j].Value;
                            dtdev.Columns.Add(nomeColuna == null ? string.Empty : nomeColuna.ToString(), typeof(string));
                        }
                        continue;
                    }

                    object[] rowValues = new object[totalColunas];
                    for (int j = 0; j < totalColunas; j++)
                    {
                        object cellValue = cells[i, j].Value;
                        rowValues[j] = cellValue == null ? string.Empty : cellValue.ToString();
                    }
                    dtdev.Rows.Add(rowValues);
                }
            }
            catch (Exception ex)
            {
                string teste = ex.ToString();
            }
            validarExecuteManual = false;
            return true;
        }
        public DataTable ExecuteImportacaoExcelDML(string ConnectionString, Worksheet worksheet,string ValorRuleIdParam,string nomreg,string ClaimRuleObjectParam,
            int SelEstructOUExecuteDML, string UsuarioLogado,string ProcesslogidExecParam)
        {
            DataTable StatusRetorno = new DataTable();

        ExecuteManual:

            try
            {
                string jsonStringAbaAcao = "";

                //Execute Procedure

                if (SelEstructOUExecuteDML == 1)
                {
                    if (worksheet != null)
                    {
                        // Cria um objeto ExportTableOptions para definir opções de exportação
                        ExportTableOptions options = new ExportTableOptions();
                        options.ExportColumnName = true; // Define a primeira linha como cabeçalho de coluna

                        if (validarExecuteManual)
                        {
                            Aspose.Cells.Cells cells = worksheet.Cells;

                            ExecuteManualExcel(worksheet, cells);

                            validarExecuteManual = false;
                        }
                        
                        DataTable dataTableAbaAcao = new DataTable();
                        if (dtdev != null && dtdev.Rows.Count > 0)
                        {
                            dataTableAbaAcao = dtdev;
                        }
                        else
                        {
                            dataTableAbaAcao = worksheet.Cells.ExportDataTable(0, 0, worksheet.Cells.MaxDataRow + 1, worksheet.Cells.MaxDataColumn + 1, options);
                        }

                        //Inserir coluna RowNumberExcel para marcar Linha do Excel quando ir para a PROC
                        dataTableAbaAcao.Columns.Add("RowNumberExcel", typeof(int));

                        int Count = 2;
                        foreach (DataRow row in dataTableAbaAcao.Rows)
                        {
                            //Se coluna houver valor de "," converte para .
                            //string teste = row[""];

                            row["RowNumberExcel"] = Count;
                            Count++;
                        }
                        DataTable dt = dataTableAbaAcao;

                        DataTable dtResult = ConvertAllColumnsToString(dataTableAbaAcao);

                        jsonStringAbaAcao = JsonConvert.SerializeObject(dtResult);

                        StatusRetorno = ExecutarProcedure(ConnectionString, "uda.uspValidarClaimRuleJson", "@JsonDML", jsonStringAbaAcao.Replace("'", ""), SelEstructOUExecuteDML, int.Parse(ClaimRuleObjectParam), UsuarioLogado, "");

                      
                        worksheet.Dispose();
                    }
                    else
                    {
                        return StatusRetorno;
                    }
                }
                else if (SelEstructOUExecuteDML == 2)
                {
                    //Aqui pesquisa primeiramente o nome da Tabela e sua respectiva Nome da Procedure
                    string _resultNomeProcedure = RetornoNomeProcedure(ConnectionString, ClaimRuleObjectParam, ValorRuleIdParam);

                    StatusRetorno = ExecutarProcedure(ConnectionString, _resultNomeProcedure.Trim(), "@JsonDML", jsonStringAbaAcao.Replace("'", ""), SelEstructOUExecuteDML, int.Parse(ClaimRuleObjectParam), UsuarioLogado, ProcesslogidExecParam);
                }
                else
                {
                    return StatusRetorno;
                }

                return StatusRetorno;

            }
            catch (Exception ex)
            {
                if (ex.ToString().Contains("The value of the cell "))
                {
                    string[] errolist = ex.Message.Split(' ');

                    //if (errolist[5].Contains("A") || errolist[5].Contains("B") || errolist[5].Contains("C")
                    //    || errolist[5].Contains("D") || errolist[5].Contains("E") || errolist[5].Contains("F")
                    //    || errolist[5].Contains("G") || errolist[5].Contains("H") || errolist[5].Contains("I")
                    //    || errolist[5].Contains("J") || errolist[5].Contains("L") || errolist[5].Contains("M")
                    //    || errolist[5].Contains("N") || errolist[5].Contains("O") || errolist[5].Contains("P")
                    //    || errolist[5].Contains("Q") || errolist[5].Contains("R") || errolist[5].Contains("S")
                    //    || errolist[5].Contains("T") || errolist[5].Contains("U") || errolist[5].Contains("V")
                    //    || errolist[5].Contains("X") || errolist[5].Contains("Z")
                    //    )
                    //{
                    //    DataTable tabela = new DataTable("ErroException");

                    //    tabela.Columns.Add("StatusRetornoErro", typeof(string));
                    //    tabela.Columns.Add("DescErro", typeof(string));
                    //    tabela.Rows.Add("ErroException", ex.Message);

                    //    return tabela;
                    //}
                    //else
                    //{
                        if (ex.ToString().Contains("should not be a string value."))
                        {
                            validarExecuteManual = true;
                            goto ExecuteManual;
                            
                            return null;
                        }
                    //}
;
                }

                return StatusRetorno;
            }
            

        }
        public class CustomDecimalConverter : Newtonsoft.Json.JsonConverter<decimal>
        {
            public override decimal ReadJson(Newtonsoft.Json.JsonReader reader, Type objectType, decimal existingValue, bool hasExistingValue, Newtonsoft.Json.JsonSerializer serializer)
            {
                return Convert.ToDecimal(reader.Value);
            }

            public override void WriteJson(Newtonsoft.Json.JsonWriter writer, decimal value, Newtonsoft.Json.JsonSerializer serializer)
            {
                // Se o valor for um número inteiro (sem parte fracionária), escreve como int
                if (value == Math.Truncate(value))
                {
                    writer.WriteValue((long)value);
                }
                else
                {
                    writer.WriteValue(value);
                }
            }
        }
      
    }
}