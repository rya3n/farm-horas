<p align="center">
  <img src="assets/capa-pixel.png" alt="Farm Horas em pixel art, com uma torre de ampulheta, hortas e uma estufa à noite" width="1080">
</p>

<p align="center">
  <img src="assets/horas-subindo.gif" alt="Animação ilustrativa em loop de um contador pixelado com horas subindo, cercado de brotos e brilhos" width="820">
</p>

# Farm Horas

Gerencie sessões Steam por AppID no Windows, sem baixar os jogos. Inicie sua lista de uma vez, acompanhe as horas por jogo e use o ajuste fino perto da meta de **3.333 horas**.

<p align="center">
  <a href="#como-compilar">Compilar no Windows</a> ·
  <a href="#como-usar">Como usar</a> ·
  <a href="#proteção-de-horas">Proteção de horas</a>
</p>

## Como usar

1. Abra a Steam e entre na sua conta.
2. [Compile o projeto](#como-compilar), abra `Release/Atualizado/FarmHoras.exe` e mantenha `steam_api64.dll` na mesma pasta.
3. Cole os AppIDs separados por vírgulas, espaços ou linhas e clique em **Adicionar à lista**. O AppID é o número após `/app/` na página do jogo na Steam. Os IDs ficam na tabela **Jogos salvos** nas próximas aberturas. A lista também recupera os IDs da versão anterior que estiverem no arquivo de AppIDs ou no histórico de sessões iniciadas.
4. Clique em **Iniciar todos** para abrir as sessões disponíveis na lista de uma vez. Você também pode iniciar pela linha de cada jogo ou selecionar vários com Ctrl e clicar em **Iniciar selecionados**. Para cadastrar e começar em um passo, use **Adicionar e iniciar**. A tabela mostra quantos jogos foram adicionados e quantas sessões estão ativas. Use **Remover da lista** para tirar os jogos selecionados com a sessão parada.
5. Acompanhe o tempo da sessão e as horas acumuladas na coluna **Total na Steam**. Ao detectar **3.333 horas** ou mais para um jogo, o Farm Horas encerra a sessão desse AppID e o remove de **Jogos salvos**. A regra também vale para jogos que já estavam na meta quando foram carregados.
6. Clique em **Parar** para encerrar uma sessão manualmente ou em **Parar todas** para encerrar todas. Fechar o Farm Horas também encerra as sessões.

Use AppIDs de jogos disponíveis na sua conta. O Farm Horas monitora quando o cliente Steam grava seu total no computador e recalcula **Até 3.333 h** e **Até a parada** automaticamente. Há também uma consulta de reserva a cada 15 segundos. A coluna exibe **—** enquanto o total estiver indisponível. A lista de AppIDs e o log ficam em `%LOCALAPPDATA%\FarmHoras`.

Use **Atualizar horas** para reler o total gravado pela Steam e recalcular **Estimativa**, **Até 3.333 h** e **Até a parada** na hora. O programa informa se encontrou um novo total. A Steam controla quando publica as horas da sessão.

## Proteção de horas

O programa faz a primeira parada com **30 minutos de margem** antes da meta. Ele preserva o tempo medido localmente entre rodadas e reaberturas. Se não puder ler o total do jogo ou gravar a proteção, ele bloqueia novas sessões. Após uma interrupção, a recuperação das reservas é tentada na abertura e ao clicar em **Atualizar horas**. Reservas antigas dependem dos registros de início e encerramento da Steam. O programa mantém o bloqueio quando faltam dados para estimar o tempo com segurança e guarda uma cópia do arquivo local antes da primeira recuperação.

Após a primeira parada, espere a Steam atualizar o total. Quando o botão **Ajuste fino** aparecer na linha do jogo, clique nele para iniciar uma rodada de até **2 minutos**, sem instalar o jogo. As rodadas de ajuste fino são iniciadas pela linha de cada jogo. O Farm Horas relê o total após fechar a sessão e aguarda um valor maior da Steam antes de liberar outra rodada. Quando houver menos de 70 segundos disponíveis até a última margem estimada de **3.332 h 59 min**, a ação fica em **Sem folga**.

A coluna **Total na Steam** mostra a última leitura do cliente. **Estimativa** inclui o tempo medido localmente pelo Farm Horas durante a sessão. **Até 3.333 h** conta quanto falta para a meta estimada. **Até a parada** conta quanto falta para o limite de segurança. As duas contagens usam horas, minutos e segundos.

A Steam controla o total oficial e pode sincronizar com atraso. O ajuste fino pode aproximar o jogo da meta com menos tempo de sobra. Horas feitas fora do Farm Horas ou ainda ausentes do total lido podem afetar o resultado. O jogo só sai da lista quando a Steam informa **3.333 horas ou mais**.

## Como compilar

Requer Windows 10 ou 11 de 64 bits com .NET Framework 4.8.

1. Baixe ou clone este repositório.
2. Crie a pasta `Dependencies` na raiz e coloque nela a biblioteca `steam_api64.dll` de 64 bits, disponível em `redistributable_bin/win64` no SDK. O código-fonte é distribuído separadamente da biblioteca da Valve. [Documentação do Steamworks SDK](https://partner.steamgames.com/doc/sdk).
3. Na raiz, execute o script com o PowerShell. Ele usa o compilador do .NET Framework instalado no Windows.

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\build.ps1 -OutputDirectory .\Release\Atualizado
```

O executável e a biblioteca Steamworks ficam em `Release\Atualizado`.

## Arte do projeto

A capa em pixel art e o GIF ficam em [`assets/`](assets/). Para gerar novamente o contador, execute `python tools/render-counter.py` em um ambiente com Pillow.

## Referências

- Projeto de referência [BDK Steam Hour Farm](https://github.com/arthurqui/BDK-Steam-Hour-Farm).
- A versão da biblioteca usada no build local é a [DLL Steamworks do projeto de referência](https://github.com/arthurqui/BDK-Steam-Hour-Farm/blob/main/Dependencies/steam_api64.dll), assinada pela Valve.
