<div align="center">

# 💌 Lenço Namorar Portugal

**Aplicação de quiosque (totem tátil) para criar um Lenço dos Namorados digital, inspirado na tradição do Minho, Portugal.**

![C#](https://img.shields.io/badge/C%23-7.3-512BD4?logo=csharp&logoColor=white)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4?logo=dotnet&logoColor=white)
![Windows Forms](https://img.shields.io/badge/Windows%20Forms-UI-0078D6?logo=windows&logoColor=white)
![Idiomas](https://img.shields.io/badge/idiomas-9-C82832)
![Ecrã](https://img.shields.io/badge/ecr%C3%A3-1080%20%C3%97%201920-1E76AA)

<img src="docs/screenshots/capa.jpg" alt="Ecrãs da aplicação: escolha do idioma, escolha da frase, lenço pronto e QR Code" width="100%">

</div>

---

## ✨ Sobre o projeto

Os **Lenços dos Namorados** são uma tradição do Minho: antigamente, a rapariga bordava um lenço com versos e desenhos e oferecia-o ao rapaz de quem gostava. Se ele o usasse em público, o namoro estava aceite.

O **Lenço Namorar Portugal** traz essa tradição para um **totem tátil vertical**. O visitante cria o seu próprio lenço em poucos passos e leva-o no telemóvel através de um **QR Code**.

Projeto desenvolvido por estudantes da **EPATV (Vila Verde, Portugal)** no âmbito da PAP, em parceria com a **Crishome / Creative Zone**.

## 🧵 Como funciona

| Passo | O que o visitante faz |
|:---:|---|
| 1 | Escolhe o **idioma** (9 bandeiras) |
| 2 | Escolhe o **modelo** do lenço: quadrado ou losango, com a figura em cima ou em baixo |
| 3 | Escolhe o **desenho**: 8 figuras, 4 delas recortadas da coleção da Crishome |
| 4 | Escolhe uma de **8 frases sobre o amor**, de autores de vários países |
| 5 | Escreve o **nome** a bordar, no teclado do ecrã ou com o dedo |
| 6 | Vê o **lenço pronto** |
| 7 | (Opcional) Recebe o lenço por **email** |
| 8 | Lê o **QR Code** com o telemóvel e descarrega o lenço |

## 📸 Ecrãs

<table>
  <tr>
    <td align="center"><img src="docs/screenshots/02_modelo.jpg" width="260"><br><sub>Modelo do lenço</sub></td>
    <td align="center"><img src="docs/screenshots/03_desenho.jpg" width="260"><br><sub>Desenho</sub></td>
    <td align="center"><img src="docs/screenshots/05_assinatura.jpg" width="260"><br><sub>Nome a bordar</sub></td>
  </tr>
</table>

## 🚀 Funcionalidades

- **9 idiomas**: português, inglês, alemão, francês, italiano, neerlandês, espanhol, estónio e hindi. O texto em **inglês aparece sempre por baixo** do da língua escolhida.
- **Textos em ficheiros simples** (`Idiomas/pt.txt`, `en.txt`, ...): as traduções e as frases mudam-se sem tocar no código.
- **Ecrã vertical e horizontal**: o layout adapta-se a 1080 × 1920 (totem) e a ecrãs deitados.
- **Títulos que se ajustam sozinhos**: o tamanho da letra é calculado para caber sempre, no máximo em 2 linhas.
- **Lenço desenhado em tempo real**, com a figura, a frase e o nome. No losango as figuras ficam sempre dentro do tracejado.
- **QR Code**: o lenço é enviado (PDF + PNG) para um servidor e o QR Code leva ao link de descarga.
- **Email opcional**, com caixa de autorização (RGPD). Liga-se e desliga-se com **Ctrl + Shift + C**.
- **Vídeo de boas-vindas** em ciclo quando ninguém está a usar o totem, e regresso automático ao início por inatividade.
- **Teclado virtual** com acentos (á, é, ç...) e assinatura com o dedo.
- **PDF gerado à mão**, sem bibliotecas externas.
- **Modo de capturas** (`--prints`) que tira automaticamente os prints de todos os ecrãs em todas as línguas.

## 🛠️ Tecnologias

- **C# 7.3** e **.NET Framework 4.7.2**
- **Windows Forms**, com **WPF `MediaElement`** (via `ElementHost`) para o vídeo de fundo
- **[QRCoder](https://github.com/codebude/QRCoder)** para gerar o QR Code
- `HttpClient` (upload *multipart*) e `SmtpClient` (email)

## 📂 Estrutura

```
LencoDosNamorados/
├── FormAssistente*.cs     # O assistente, dividido por passos (Frase, Grafismo, Email, Fim, Equipa...)
├── DesenhoLenco.cs        # Desenho do lenço (figura, frase, assinatura)
├── Idioma.cs              # Lê os textos da pasta Idiomas
├── Idiomas/               # pt.txt, en.txt, de.txt... (chave = texto)
├── Grafismos/             # Imagens do lenço e as 8 figuras (pasta Opcoes)
├── CrisHome.cs            # Envio do lenço para o servidor e link do QR Code
├── EmailPostal.cs         # Envio por email (opcional)
├── PdfSimples.cs          # Criação do PDF sem bibliotecas
├── FundoVideo.cs          # Vídeo do ecrã inicial
└── Video/                 # Vídeos (vertical e horizontal)
```

## ▶️ Como executar

1. Abrir `LencoDosNamorados.slnx` no **Visual Studio 2022**.
2. Restaurar os pacotes NuGet (QRCoder).
3. Copiar `Email.secreto.exemplo.config` para **`Email.secreto.config`** e preencher a chave do servidor e, se quiser, a conta de email.
   > ⚠️ O `Email.secreto.config` tem dados privados e **nunca** vai para o GitHub (está no `.gitignore`).
4. Compilar e executar (**F5**).

Para tirar os prints de todos os ecrãs:

```bat
LencoDosNamorados.exe --prints --vertical
```

## 👥 Equipa

Desenvolvido por estudantes do curso de **Técnico de Informática de Gestão** da **EPATV**:

**Bonifácio Silva** · **Ivan Oliveira** · **Jasmin Guimarães** · **Kevin Ferreira** · **Lara Fernandes**

Em parceria com a **Crishome / Creative Zone**.

---

<div align="center">
<sub>Feito com ❤️ no Minho, Portugal</sub>
</div>
