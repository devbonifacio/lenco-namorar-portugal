Passos Modelo e Assinatura adaptados ao ecrã tátil

Novos ficheiros:
- Postal.cs: guarda as escolhas do visitante (idioma, modelo, frase, assinatura)
- DesenhoLenco.cs: desenho do lenço (quadrado ou losango, festões, coração e flores)
- ControlosToque.cs: cartões dos modelos, miniatura, área de desenho e teclado virtual
- FormAssistente.Passos.cs: lógica dos passos novos

Alterações:
- Idioma: ao tocar numa bandeira avança sozinho
- Modelo: 4 modelos (quadrado/losango, figura em cima/baixo); tocar escolhe e avança
- Assinatura (nova aba): teclado virtual com acentos ou escrever com o dedo,
  orientação reta ou inclinada, botões Limpar e Concluir
- Miniatura do lenço fixa no canto superior direito a partir do passo Modelo
- Seta de avançar só aparece quando o passo está concluído
- Abas do topo escondidas e conteúdo de cada passo centrado no ecrã
- Textos novos traduzidos nos 9 idiomas (Idioma.cs)
