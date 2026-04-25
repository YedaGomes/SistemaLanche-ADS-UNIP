Sistema de Controle de Estoque PDV - Rede LANCHE
Este projeto é uma solução prática desenvolvida para a disciplina de integração de sistemas da UNIP (Universidade Paulista). O foco principal foi resolver desafios reais de logística e segurança alimentar utilizando a integração entre C# (Windows Forms) e SQL Server.

1.Cenário e Desafio
O objetivo foi gerenciar o estoque de produtos perecíveis de uma rede de lanchonetes, onde o controle de temperatura e a validade são críticos para a operação e segurança do consumidor.

2.Funcionalidades Principais
Gestão de Perecíveis: Cadastro completo de produtos com monitoramento de temperatura e data de validade.

3.Regras de Negócio (RN):

Bloqueio automático de cadastro para temperaturas fora da faixa de segurança (2°C a 8°C).

Alerta crítico para risco sanitário em temperaturas acima de 7°C.

Segurança e Integridade (MFA): Implementação de Token de Autenticação Multifator para operações sensíveis, como a exclusão de itens do estoque.

Monitoramento Visual (UX): Interface dinâmica que utiliza alertas visuais (Cores Yellow/Red) no DataGridView para sinalizar estoque baixo ou produtos próximos ao vencimento.

Modo de Contingência (Offline): Sistema preparado para salvar registros localmente em arquivo de texto caso a conexão com o banco de dados falhe (Resiliência de Dados).

Auditoria: Geração automática de logs de transação para rastreabilidade de entrada de itens.

4.Tecnologias Utilizadas
- Linguagem: C# (.NET Core / Framework)

- Interface: Windows Forms (WinForms)

- Banco de Dados: SQL Server (T-SQL)

- Segurança: Simulação de MFA e Mascaramento de Dados (LGPD compliance).

5.Estrutura do Banco de Dados
O sistema utiliza uma tabela centralizada Estoque que armazena:

- NomeProduto

- Temperatura

- DataValidade

- Quantidade

Telas da Interface WindowsForm:

<img width="924" height="570" alt="{95116294-7D67-4B08-AD85-D06097923670}" src="https://github.com/user-attachments/assets/33c68fc9-ee09-4cca-bdc2-015d8b37ac93" />
Nessa tela a interface de autenticação permite que somente o usuário com o token acesse a exclusão do item.
Obs: A ideia de ter os itens com nomes privados "****" é apenas pra simular e ilustrar a proposta de proteção de dados, embora esses sejam apenas nomes de perecíveis,
é possível usar a mesma ideia para dados sensíveis de clientes por exemplo.
<img width="411" height="195" alt="{F9709C98-FD1D-4B26-B189-CEC8D7AA3349}" src="https://github.com/user-attachments/assets/fdac9416-7f51-4b95-8c8c-9a050693fbad" />
Após a exclusão e aviso, é possível notar que o último item adicionado sumiu do registro.

<img width="891" height="535" alt="{26151551-837C-469B-A1BD-B5F1AE684CB5}" src="https://github.com/user-attachments/assets/7c69acb6-08e3-419e-a524-f82393ce238e" />
Aqui adicionamos outro item com estoque abaixo do mínimo, e com validade próxima para evidenciar o alerta, assim como sua tonalidade fica em amarelo como os demais itens de teste.


