```markdown
# Termo.ConsoleApp

Um jogo de console inspirado no jogo chamado "Termo" (Wordle em português), desenvolvido em C#.  
O objetivo é adivinhar a palavra secreta em até 5 tentativas, digitando uma letra ou um palpite completo.
Feita em atividade da Acadermia do Programador (2026).

---

## Como funciona

1. Ao iniciar, o jogo exibe um cabeçalho com instruções.
2. Uma palavra secreta é sorteada aleatoriamente de uma lista pré-definida.
3. O jogador pode:
   - Digitar uma letra isolada → se a letra existir, ela é revelada nas posições corretas.
   - Digitar uma palavra inteira → cada letra é avaliada:
     - Verde: letra correta na posição correta.
     - Amarelo: letra existe na palavra, mas em outra posição.
     - Vermelho: letra não existe na palavra.
4. O jogo termina quando:
   - O jogador acerta a palavra secreta.
   - Esgota-se o número máximo de tentativas (5).
5. Ao final, o jogador pode escolher se deseja jogar novamente.

---

## Estrutura do código

O projeto está dividido em quatro classes principais:

### Program
- Ponto de entrada da aplicação.
- Controla o loop principal do jogo.
- Chama os métodos de UI, Game e LoopHolder.

### UI
- Responsável pela interface visual no console.
- Métodos:
  - ShowHeader() → imprime o cabeçalho inicial.
  - ShowLetter() → mostra a palavra oculta com "_".
  - ShowLetters() → mostra a palavra com letras já descobertas em cores.
  - ShowPreviousGuesses() → mostra as tentativas anteriores registradas

### Game
- Contém a lógica principal do jogo.
- Métodos:
  - SortWord() → sorteia um índice para escolher a palavra secreta.
  - GetWord(int Num) → retorna a palavra correspondente ao índice.
  - RunGame(string SecretWord) → executa o loop de tentativas, valida os palpites e imprime feedback colorido.

### LoopHolder
- Controla se o jogador deseja jogar novamente.
- Método:
  - Retry() → pergunta ao usuário [s/n] e retorna true ou false.

---

## Feedback visual

- Verde → letra correta na posição correta.  
- Amarelo → letra existe na palavra, mas em outra posição.  
- Vermelho → letra não existe na palavra.  
- Cinza → posição ainda não revelada.

---

## Executando o jogo

1. Compile o projeto:
   ```bash
   dotnet build
   ```
2. Execute:
   ```bash
   dotnet run
   ```

---

## Exemplo de execução

```
Bem vindo ao jogo Termo!

O objetivo é adivinhar a palavra secreta, letra por letra ou escrevendo um palpite.

Boa sorte!

Tentativa 1 de 5
_ _ _ _ _

Digite uma letra ou um palpite para a palavra secreta:

```