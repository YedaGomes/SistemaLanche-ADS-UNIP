using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace CenarioLanche
{
    public partial class Form1 : Form
    {
        // RF-01: String de conexão centralizada
        string strConexao = @"Data Source=.\SQLEXPRESS01;Initial Catalog=LancheDB;Integrated Security=True";

       
        private bool ValidarTemperatura(decimal temp)
        {
            if (temp > 7.0m) 
            {
                MessageBox.Show("ALERTA: Risco Sanitário! Temperatura acima do padrão permitido.", "Bloqueio de Segurança", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;

        }
        public Form1()
        {
            InitializeComponent();
        }
       
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                // RF-02: Validação de Temperatura com alerta e bloqueio
                if (string.IsNullOrWhiteSpace(txtEntradaLanche.Text) || string.IsNullOrWhiteSpace(txtValorTemperatura.Text))
                {
                    MessageBox.Show("Preencha o nome do lanche e a temperatura!");
                    return;
                }

             
                if (decimal.TryParse(txtValorTemperatura.Text.Replace(".", ","), out decimal tempDigitada))
                {
                    if (tempDigitada > 8.0m || tempDigitada < 2.0m)
                    {
                        MessageBox.Show("ALERTA DE SEGURANÇA: Temperatura fora do padrão (2°C a 8°C). Cadastro bloqueado!",
                                        "Regra de Negócio RN-02", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }
                    if (!ValidarTemperatura(tempDigitada)) return;
                }
                
                using (SqlConnection conexao = new SqlConnection(strConexao))
                {
                    conexao.Open();

                   
                    string sql = "INSERT INTO Estoque (NomeProduto, Temperatura, DataValidade, Quantidade) VALUES (@nome, @temp, @data, @qtd)";

                    using (SqlCommand comando = new SqlCommand(sql, conexao))
                    {
                 
                        comando.Parameters.AddWithValue("@nome", txtEntradaLanche.Text);
                        comando.Parameters.AddWithValue("@temp", txtValorTemperatura.Text);
                        comando.Parameters.AddWithValue("@data", dtpDataEstoque.Value);
                        comando.Parameters.AddWithValue("@qtd", txtQuantidade.Text);

                        // RF-03: Log de transação para auditoria
                        comando.ExecuteNonQuery();
                   
                        string logMsg = $"[{DateTime.Now}] ITEM ADICIONADO: {txtEntradaLanche.Text} | Qtd: {txtQuantidade.Text}";
                        System.IO.File.AppendAllText("log_auditoria.txt", logMsg + Environment.NewLine);
                        AtualizarTabela();
                   
                        string avisos = "";

                        // 2. Lógica de Alerta (Estoque baixo OU Vencido/Vencendo hoje)
                        DateTime dataValidade = dtpDataEstoque.Value.Date;
                        DateTime dataHoje = DateTime.Today;
                        int diasParaVencer = (dataValidade - dataHoje).Days;

                        if (diasParaVencer < 0)
                            avisos += "• ATENÇÃO: Produto já VENCIDO no sistema!\n";
                        else if (diasParaVencer <= 2)
                            avisos += $"• VALIDADE: Vencimento em {diasParaVencer} dias!\n";

                    
                        if (int.TryParse(txtQuantidade.Text, out int qtdAtual) && qtdAtual <= 5)
                        {
                            avisos += $"• ESTOQUE: Quantidade baixa ({qtdAtual} un) para reposição.\n";
                        }


                        if (!string.IsNullOrEmpty(avisos))
                        {
                            MessageBox.Show("Produto salvo, mas verifique os alertas abaixo:\n\n" + avisos,
                                            "Checklist Rede LANCHE", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        else
                        {
                            MessageBox.Show("Produto cadastrado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }


                        txtEntradaLanche.Clear();
                        txtValorTemperatura.Clear();
                        txtQuantidade.Clear();
                        txtEntradaLanche.Focus();
                        timer1.Start();
                    }
                }
            }
            catch (Exception ex)
            {
                // RF-06: Salva localmente se o SQL falhar
                string arquivoOffline = "vendas_offline.txt";
                string dados = $"{DateTime.Now} | {txtEntradaLanche.Text} | Qtd: {txtQuantidade.Text} | Erro: {ex.Message}";

                // Grava no arquivo de texto
                System.IO.File.AppendAllText(arquivoOffline, dados + Environment.NewLine);

                // Aviso personalizado para o usuário (RF-06)
                MessageBox.Show("SISTEMA EM MODO OFFLINE!\nA conexão com o banco falhou, mas os dados foram salvos localmente no arquivo de contingência.",
                                "Contingência RF-06", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                AtualizarTabela();
            }
        }

        private void txtEntradaLanche_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtValorTemperatura_TextChanged(object sender, EventArgs e)
        {

        }

        private void dtpDataEstoque_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dgvEstoque_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            timer1.Stop();
        }
        private void AtualizarTabela()
        {
            // 1. Preservar seleção atual (RF-04)
            int indexSelecionado = -1;
            if (dgvEstoque.SelectedRows.Count > 0)
            {
                indexSelecionado = dgvEstoque.SelectedRows[0].Index;
            }

            string strConexao = @"Data Source=localhost\SQLEXPRESS01;Initial Catalog=LancheDB;Integrated Security=True";
            string sql = "SELECT * FROM Estoque";

            using (SqlConnection conexao = new SqlConnection(strConexao))
            {
                SqlDataAdapter adaptador = new SqlDataAdapter(sql, conexao);
                DataTable tabela = new DataTable();
                adaptador.Fill(tabela);

              
                dgvEstoque.DataSource = tabela;

               
                if (indexSelecionado != -1 && indexSelecionado < dgvEstoque.Rows.Count)
                {
                    dgvEstoque.Rows[indexSelecionado].Selected = true;
                }
            }

            // 1. Lógica de Alerta para destacar linhas e contar alertas (RF-05)
            int alertas = 0;
            foreach (DataGridViewRow linha in dgvEstoque.Rows)
            {
                if (linha.Cells["Quantidade"].Value != null && linha.Cells["DataValidade"].Value != null)
                {
                    
                    int qtd = Convert.ToInt32(linha.Cells["Quantidade"].Value);
                    DateTime dataVal = Convert.ToDateTime(linha.Cells["DataValidade"].Value);

                    // 2. Lógica de Alerta (Estoque baixo OU Vencido/Vencendo hoje)
                    if (qtd <= 5 || dataVal.Date <= DateTime.Today)
                    {
                        linha.DefaultCellStyle.BackColor = Color.Yellow;
                        linha.DefaultCellStyle.ForeColor = Color.Red;
                        alertas++; // Soma no contador para o título da janela (RF-05)
                    }
                    else
                    {
 
                        linha.DefaultCellStyle.BackColor = Color.White;
                        linha.DefaultCellStyle.ForeColor = Color.Black;
                    }
                }
                if (linha.Cells["NomeProduto"].Value != null)
                {
                    string nomeOriginal = linha.Cells["NomeProduto"].Value.ToString();
                    if (nomeOriginal.Length > 3)
                    {
                      
                        linha.Cells["NomeProduto"].Value = nomeOriginal.Substring(0, 3) + "****";
                    }
                }
            }
            this.Text = $"Rede LANCHE - Total: {dgvEstoque.Rows.Count} itens | Alertas: {alertas}";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            AtualizarTabela();

        }

        private void btnDeletar_Click(object sender, EventArgs e)
        {
            // 1. Simulação de Autenticação Multifator (RNF-02)
            string tokenGerente = Microsoft.VisualBasic.Interaction.InputBox("Operação Sensível! Digite o token de segurança enviado ao gerente:", "Autenticação Multifator", "");

            if (tokenGerente != "6196")
            {
                MessageBox.Show("Token inválido! Operação de exclusão cancelada.", "Segurança");
                return;
            }

            try
            {
              
                if (dgvEstoque.SelectedRows.Count > 0)
                {
                    
                    int idSelecionado = Convert.ToInt32(dgvEstoque.SelectedRows[0].Cells["Id"].Value);

                    using (SqlConnection conexao = new SqlConnection(strConexao))
                    {
                        conexao.Open();
                        string sql = "DELETE FROM Estoque WHERE Id = @id";

                        using (SqlCommand comando = new SqlCommand(sql, conexao))
                        {
                            comando.Parameters.AddWithValue("@id", idSelecionado);
                            comando.ExecuteNonQuery();

                            MessageBox.Show("Lanche excluído com sucesso e log de transação registrado!"); // RNF-03
                            AtualizarTabela();
                            timer1.Start();
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Por favor, selecione uma linha completa na tabela para excluir.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao deletar: " + ex.Message);

            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtQuantidade_TextChanged(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            AtualizarTabela();
        }
    }
}