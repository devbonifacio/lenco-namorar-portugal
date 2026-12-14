using System.Collections.Generic;

namespace LencoDosNamorados
{
    // Guarda o idioma atual e devolve os textos traduzidos.
    // Uso: Idioma.T("aba_idioma")  ->  "Idioma" (pt), "Sprache" (de), ...
    public static class Idioma
    {
        // Código do idioma ativo ("pt", "de", "fr", ...). Começa em português.
        public static string Atual { get; set; } = "pt";

        // Dicionário: idioma -> (chave -> texto)
        private static readonly Dictionary<string, Dictionary<string, string>> _textos =
            new Dictionary<string, Dictionary<string, string>>
        {
            { "pt", new Dictionary<string, string>
                {
                    { "titulo_janela", "Lenço Namorar Portugal" },
                    { "aba_idioma", "Idioma" },
                    { "aba_modelo", "Modelo" },
                    { "aba_mensagem", "Mensagem" },
                    { "aba_previsualizacao", "Pré-visualização" },
                    { "aba_exportar", "Exportar" },
                    { "lbl_idioma", "Escolha o idioma" },
                    { "idioma_com_nomes", "Com nomes" },   // opção: nomes por baixo das bandeiras
                    { "idioma_so_bandeiras", "Só bandeiras" },
                    { "lbl_modelo", "Escolha o modelo do lenço" },
                    { "lbl_previsualizacao", "O seu Lenço Namorar Portugal está pronto!" },
                    { "lbl_exportar", "Guarde o seu Lenço Namorar Portugal" },
                    { "para", "Para:" },
                    { "de", "De:" },
                    { "mensagem", "Mensagem:" },
                    // Passos Modelo e Assinatura
                    { "aba_assinatura", "Assinatura" },
                    { "lbl_assinatura", "Que nome quer bordar no seu Lenço Namorar Portugal?" },
                    { "formato_quadrado", "Quadrado" },
                    { "formato_losango", "Losango" },
                    { "figura_cima", "Figura em cima" },
                    { "figura_baixo", "Figura em baixo" },
                    { "assin_teclado", "Teclado" },
                    { "assin_dedo", "Escrever com o dedo" },
                    { "assin_reta", "Reta" },
                    { "assin_inclinada", "Inclinada" },
                    { "btn_limpar", "Limpar" },
                    { "btn_concluir", "Concluir" },
                    { "assin_dica_dedo", "Escreva aqui o seu nome com o dedo" },
                    { "tecla_espaco", "Espaço" },
                    { "tecla_apagar", "Apagar" },
                    { "assin_vazia", "Escreva ou desenhe o seu nome primeiro" },
                    // Passo Frase (frases PROVISÓRIAS: trocar pelas das clientes)
                    { "lbl_frase", "Escolha uma frase" },
                    // QR Code (servidor CrisHome)
                    { "qr_a_preparar", "A preparar o seu QR Code…" },
                    { "qr_erro", "Não foi possível criar o QR Code. Verifique a ligação à internet." },
                    { "qr_tentar", "Toque aqui para tentar de novo." },
                    { "btn_ok", "OK" },   // seta direita da Pré-visualização (curto: tem de caber na bolinha)
                    // Textos novos das clientes (versão PT; as outras línguas usam o inglês até chegarem as traduções)
                    { "qr_instrucao", "Leia o código QR com a câmara do seu telemóvel para descarregar a sua criação." },
                    { "email_consentimento", "Autorizo a Crishome a usar o meu endereço de e-mail exclusivamente para me enviar o ficheiro do Lenço dos Namorados que acabei de criar." },
                    { "email_falta_consentimento", "Para enviar, marque primeiro a autorização." },
                    { "fim_creditos", "Aplicação desenvolvida por estudantes da EPATV, em parceria com a Crishome." },
                    { "btn_equipa", "Conheça a equipa" },
                    { "equipa_titulo", "Conheça a equipa" },
                    { "equipa_lead", "Conheça a equipa que fez esta aplicação acontecer com dedicação e profissionalismo." },
                    { "equipa_texto1", "Aplicação desenvolvida por estudantes da EPATV, Vila Verde, Portugal, em parceria com a Crishome." },
                    { "equipa_texto2", "Este projeto mostra o valor da colaboração entre empresas e escolas. Os estudantes aplicam o que aprendem num projeto real e, em conjunto, dão uma nova forma de partilhar uma tradição portuguesa." },
                    { "equipa_voltar", "Voltar" },
                    // Passo Grafismo
                    { "aba_grafismo", "Desenho" },
                    { "lbl_grafismo", "Escolha o desenho do lenço" },
                    // Ecrã final (agradecimento)
                    { "btn_terminar", "Terminar" },
                    { "fim_obrigado", "Obrigado/a por criar a sua mensagem de amor connosco!" },
                    { "fim_texto", "Esperamos que tenha gostado de criar o seu Lenço Namorar Portugal e que leve consigo um pouco das tradições do Minho, Portugal!" },
                    { "fim_contagem", "A voltar ao início em {0}..." },
                    { "fim_recomecar", "Começar de novo" },
                    { "btn_gerar_qr", "Gerar QR Code" },
                    // Passo Email (opcional)
                    { "aba_email", "Email" },
                    { "lbl_email", "Receba o seu Lenço Namorar Portugal por email" },
                    { "email_exemplo", "nome@exemplo.com" },
                    { "email_enviar", "Enviar" },
                    { "email_invalido", "Este email não parece correto. Confirme, por favor." },
                    { "email_a_enviar", "A enviar..." },
                    { "email_enviado", "Postal enviado! Veja a sua caixa de correio." },
                    { "email_erro", "Não foi possível enviar agora. Tente outra vez ou continue com a seta." },
                    { "email_assunto", "O seu Lenço Namorar Portugal" },
                    { "email_corpo", "Olá!\n\nEm anexo está o Lenço Namorar Portugal que criou.\n\nObrigado/a por criar a sua mensagem de amor connosco!" },
                    { "frase_1", "Amor para sempre" },
                    { "frase_2", "Guardado no coração" },
                    { "frase_3", "Do Minho com carinho" },
                    { "frase_4", "Tu és o meu tesouro" }
                }
            },
            { "de", new Dictionary<string, string>
                {
                    { "titulo_janela", "Lenço dos Namorados" },
                    { "aba_idioma", "Sprache" },
                    { "aba_modelo", "Vorlage" },
                    { "aba_mensagem", "Nachricht" },
                    { "aba_previsualizacao", "Vorschau" },
                    { "aba_exportar", "Exportieren" },
                    { "lbl_idioma", "Wähle die Sprache" },
                    { "idioma_com_nomes", "Mit Namen" },   // opção: nomes por baixo das bandeiras
                    { "idioma_so_bandeiras", "Nur Flaggen" },
                    { "lbl_modelo", "Wähle die Vorlage des Tuchs" },
                    { "lbl_previsualizacao", "So sieht dein Tuch aus" },
                    { "lbl_exportar", "Speichere dein Tuch" },
                    { "para", "An:" },
                    { "de", "Von:" },
                    { "mensagem", "Nachricht:" },
                    // Passos Modelo e Assinatura
                    { "aba_assinatura", "Unterschrift" },
                    { "lbl_assinatura", "Unterschreibe dein Tuch" },
                    { "formato_quadrado", "Quadrat" },
                    { "formato_losango", "Raute" },
                    { "figura_cima", "Motiv oben" },
                    { "figura_baixo", "Motiv unten" },
                    { "assin_teclado", "Tastatur" },
                    { "assin_dedo", "Mit dem Finger schreiben" },
                    { "assin_reta", "Gerade" },
                    { "assin_inclinada", "Schräg" },
                    { "btn_limpar", "Alles löschen" },
                    { "btn_concluir", "Fertig" },
                    { "assin_dica_dedo", "Schreibe hier deinen Namen mit dem Finger" },
                    { "tecla_espaco", "Leertaste" },
                    { "tecla_apagar", "Löschen" },
                    { "assin_vazia", "Schreibe oder zeichne zuerst deinen Namen" },
                    // Passo Frase (frases PROVISÓRIAS: trocar pelas das clientes)
                    { "lbl_frase", "Wähle einen Spruch" },
                    // QR Code (servidor CrisHome)
                    { "qr_a_preparar", "Ihr QR-Code wird vorbereitet…" },
                    { "qr_erro", "Der QR-Code konnte nicht erstellt werden. Bitte prüfen Sie die Internetverbindung." },
                    { "btn_ok", "OK" },   // seta direita da Pré-visualização (curto: tem de caber na bolinha)
                    // Passo Grafismo
                    { "aba_grafismo", "Motiv" },
                    { "lbl_grafismo", "Wähle das Motiv des Tuchs" },
                    // Ecrã final (agradecimento)
                    { "btn_terminar", "Beenden" },
                    { "fim_obrigado", "Danke für Ihren Besuch!" },
                    { "fim_texto", "Wir hoffen, Ihnen gefällt Ihr Lenço dos Namorados." },
                    { "fim_contagem", "Zurück zum Anfang in {0}..." },
                    { "fim_recomecar", "Neu beginnen" },
                    { "btn_gerar_qr", "QR-Code erstellen" },
                    // Passo Email (opcional)
                    { "aba_email", "E-Mail" },
                    { "lbl_email", "Geben Sie Ihre E-Mail-Adresse ein, um die Karte zu erhalten" },
                    { "email_exemplo", "name@beispiel.de" },
                    { "email_enviar", "Senden" },
                    { "email_invalido", "Diese E-Mail-Adresse scheint nicht richtig zu sein. Bitte prüfen." },
                    { "email_a_enviar", "Wird gesendet..." },
                    { "email_enviado", "Karte gesendet! Schauen Sie in Ihr Postfach." },
                    { "email_erro", "Senden gerade nicht möglich. Bitte erneut versuchen oder mit dem Pfeil weitergehen." },
                    { "email_assunto", "Ihr Lenço dos Namorados" },
                    { "email_corpo", "Hallo!\n\nIm Anhang finden Sie die Karte, die Sie mit dem Lenço dos Namorados gestaltet haben.\n\nVielen Dank für Ihren Besuch!" },
                    { "frase_1", "Liebe für immer" },
                    { "frase_2", "Im Herzen bewahrt" },
                    { "frase_3", "Aus dem Minho mit Liebe" },
                    { "frase_4", "Du bist mein Schatz" }
                }
            },
            { "fr", new Dictionary<string, string>
                {
                    { "titulo_janela", "Lenço dos Namorados" },
                    { "aba_idioma", "Langue" },
                    { "aba_modelo", "Modèle" },
                    { "aba_mensagem", "Message" },
                    { "aba_previsualizacao", "Aperçu" },
                    { "aba_exportar", "Exporter" },
                    { "lbl_idioma", "Choisissez la langue" },
                    { "idioma_com_nomes", "Avec les noms" },   // opção: nomes por baixo das bandeiras
                    { "idioma_so_bandeiras", "Drapeaux seuls" },
                    { "lbl_modelo", "Choisissez le modèle du mouchoir" },
                    { "lbl_previsualizacao", "Voici votre mouchoir" },
                    { "lbl_exportar", "Enregistrez votre mouchoir" },
                    { "para", "Pour :" },
                    { "de", "De :" },
                    { "mensagem", "Message :" },
                    // Passos Modelo e Assinatura
                    { "aba_assinatura", "Signature" },
                    { "lbl_assinatura", "Signez votre mouchoir" },
                    { "formato_quadrado", "Carré" },
                    { "formato_losango", "Losange" },
                    { "figura_cima", "Motif en haut" },
                    { "figura_baixo", "Motif en bas" },
                    { "assin_teclado", "Clavier" },
                    { "assin_dedo", "Écrire avec le doigt" },
                    { "assin_reta", "Droite" },
                    { "assin_inclinada", "Inclinée" },
                    { "btn_limpar", "Tout effacer" },
                    { "btn_concluir", "Terminer" },
                    { "assin_dica_dedo", "Écrivez ici votre nom avec le doigt" },
                    { "tecla_espaco", "Espace" },
                    { "tecla_apagar", "Effacer" },
                    { "assin_vazia", "Écrivez ou dessinez d'abord votre nom" },
                    // Passo Frase (frases PROVISÓRIAS: trocar pelas das clientes)
                    { "lbl_frase", "Choisissez une phrase" },
                    // QR Code (servidor CrisHome)
                    { "qr_a_preparar", "Préparation de votre QR code…" },
                    { "qr_erro", "Impossible de créer le QR code. Vérifiez la connexion Internet." },
                    { "btn_ok", "OK" },   // seta direita da Pré-visualização (curto: tem de caber na bolinha)
                    // Passo Grafismo
                    { "aba_grafismo", "Motif" },
                    { "lbl_grafismo", "Choisissez le motif du mouchoir" },
                    // Ecrã final (agradecimento)
                    { "btn_terminar", "Terminer" },
                    { "fim_obrigado", "Merci de votre visite !" },
                    { "fim_texto", "Nous espérons que votre Lenço dos Namorados vous plaît." },
                    { "fim_contagem", "Retour au début dans {0}..." },
                    { "fim_recomecar", "Recommencer" },
                    { "btn_gerar_qr", "Créer le code QR" },
                    // Passo Email (opcional)
                    { "aba_email", "E-mail" },
                    { "lbl_email", "Saisissez votre e-mail pour recevoir la carte" },
                    { "email_exemplo", "nom@exemple.fr" },
                    { "email_enviar", "Envoyer" },
                    { "email_invalido", "Cette adresse e-mail ne semble pas correcte. Veuillez vérifier." },
                    { "email_a_enviar", "Envoi en cours..." },
                    { "email_enviado", "Carte envoyée ! Consultez votre boîte de réception." },
                    { "email_erro", "Envoi impossible pour le moment. Réessayez ou continuez avec la flèche." },
                    { "email_assunto", "Votre Lenço dos Namorados" },
                    { "email_corpo", "Bonjour !\n\nVous trouverez en pièce jointe la carte que vous avez créée avec le Lenço dos Namorados.\n\nMerci de votre visite !" },
                    { "frase_1", "Amour pour toujours" },
                    { "frase_2", "Gardé dans le cœur" },
                    { "frase_3", "Du Minho avec tendresse" },
                    { "frase_4", "Tu es mon trésor" }
                }
            },
            { "it", new Dictionary<string, string>
                {
                    { "titulo_janela", "Lenço dos Namorados" },
                    { "aba_idioma", "Lingua" },
                    { "aba_modelo", "Modello" },
                    { "aba_mensagem", "Messaggio" },
                    { "aba_previsualizacao", "Anteprima" },
                    { "aba_exportar", "Esporta" },
                    { "lbl_idioma", "Scegli la lingua" },
                    { "idioma_com_nomes", "Con i nomi" },   // opção: nomes por baixo das bandeiras
                    { "idioma_so_bandeiras", "Solo bandiere" },
                    { "lbl_modelo", "Scegli il modello del fazzoletto" },
                    { "lbl_previsualizacao", "Ecco il tuo fazzoletto" },
                    { "lbl_exportar", "Salva il tuo fazzoletto" },
                    { "para", "Per:" },
                    { "de", "Da:" },
                    { "mensagem", "Messaggio:" },
                    // Passos Modelo e Assinatura
                    { "aba_assinatura", "Firma" },
                    { "lbl_assinatura", "Firma il tuo fazzoletto" },
                    { "formato_quadrado", "Quadrato" },
                    { "formato_losango", "Rombo" },
                    { "figura_cima", "Figura in alto" },
                    { "figura_baixo", "Figura in basso" },
                    { "assin_teclado", "Tastiera" },
                    { "assin_dedo", "Scrivi con il dito" },
                    { "assin_reta", "Dritta" },
                    { "assin_inclinada", "Inclinata" },
                    { "btn_limpar", "Cancella tutto" },
                    { "btn_concluir", "Fatto" },
                    { "assin_dica_dedo", "Scrivi qui il tuo nome con il dito" },
                    { "tecla_espaco", "Spazio" },
                    { "tecla_apagar", "Cancella" },
                    { "assin_vazia", "Scrivi o disegna prima il tuo nome" },
                    // Passo Frase (frases PROVISÓRIAS: trocar pelas das clientes)
                    { "lbl_frase", "Scegli una frase" },
                    // QR Code (servidor CrisHome)
                    { "qr_a_preparar", "Stiamo preparando il tuo QR code…" },
                    { "qr_erro", "Impossibile creare il QR code. Controlla la connessione a Internet." },
                    { "btn_ok", "OK" },   // seta direita da Pré-visualização (curto: tem de caber na bolinha)
                    // Passo Grafismo
                    { "aba_grafismo", "Disegno" },
                    { "lbl_grafismo", "Scegli il disegno del fazzoletto" },
                    // Ecrã final (agradecimento)
                    { "btn_terminar", "Termina" },
                    { "fim_obrigado", "Grazie per la visita!" },
                    { "fim_texto", "Speriamo che il tuo Lenço dos Namorados ti piaccia." },
                    { "fim_contagem", "Ritorno all'inizio tra {0}..." },
                    { "fim_recomecar", "Ricomincia" },
                    { "btn_gerar_qr", "Crea codice QR" },
                    // Passo Email (opcional)
                    { "aba_email", "Email" },
                    { "lbl_email", "Scrivi la tua email per ricevere la cartolina" },
                    { "email_exemplo", "nome@esempio.it" },
                    { "email_enviar", "Invia" },
                    { "email_invalido", "Questa email non sembra corretta. Controlla, per favore." },
                    { "email_a_enviar", "Invio in corso..." },
                    { "email_enviado", "Cartolina inviata! Controlla la tua casella di posta." },
                    { "email_erro", "Impossibile inviare ora. Riprova o continua con la freccia." },
                    { "email_assunto", "Il tuo Lenço dos Namorados" },
                    { "email_corpo", "Ciao!\n\nIn allegato trovi la cartolina che hai creato con il Lenço dos Namorados.\n\nGrazie della visita!" },
                    { "frase_1", "Amore per sempre" },
                    { "frase_2", "Custodito nel cuore" },
                    { "frase_3", "Dal Minho con affetto" },
                    { "frase_4", "Sei il mio tesoro" }
                }
            },
            { "nl", new Dictionary<string, string>
                {
                    { "titulo_janela", "Lenço dos Namorados" },
                    { "aba_idioma", "Taal" },
                    { "aba_modelo", "Model" },
                    { "aba_mensagem", "Bericht" },
                    { "aba_previsualizacao", "Voorbeeld" },
                    { "aba_exportar", "Exporteren" },
                    { "lbl_idioma", "Kies de taal" },
                    { "idioma_com_nomes", "Met namen" },   // opção: nomes por baixo das bandeiras
                    { "idioma_so_bandeiras", "Alleen vlaggen" },
                    { "lbl_modelo", "Kies het model van de zakdoek" },
                    { "lbl_previsualizacao", "Zo ziet je zakdoek eruit" },
                    { "lbl_exportar", "Sla je zakdoek op" },
                    { "para", "Aan:" },
                    { "de", "Van:" },
                    { "mensagem", "Bericht:" },
                    // Passos Modelo e Assinatura
                    { "aba_assinatura", "Handtekening" },
                    { "lbl_assinatura", "Onderteken je zakdoek" },
                    { "formato_quadrado", "Vierkant" },
                    { "formato_losango", "Ruit" },
                    { "figura_cima", "Figuur boven" },
                    { "figura_baixo", "Figuur onder" },
                    { "assin_teclado", "Toetsenbord" },
                    { "assin_dedo", "Schrijven met je vinger" },
                    { "assin_reta", "Recht" },
                    { "assin_inclinada", "Schuin" },
                    { "btn_limpar", "Alles wissen" },
                    { "btn_concluir", "Klaar" },
                    { "assin_dica_dedo", "Schrijf hier je naam met je vinger" },
                    { "tecla_espaco", "Spatie" },
                    { "tecla_apagar", "Wissen" },
                    { "assin_vazia", "Schrijf of teken eerst je naam" },
                    // Passo Frase (frases PROVISÓRIAS: trocar pelas das clientes)
                    { "lbl_frase", "Kies een zin" },
                    // QR Code (servidor CrisHome)
                    { "qr_a_preparar", "Uw QR-code wordt voorbereid…" },
                    { "qr_erro", "De QR-code kon niet worden gemaakt. Controleer de internetverbinding." },
                    { "btn_ok", "OK" },   // seta direita da Pré-visualização (curto: tem de caber na bolinha)
                    // Passo Grafismo
                    { "aba_grafismo", "Motief" },
                    { "lbl_grafismo", "Kies het motief van de zakdoek" },
                    // Ecrã final (agradecimento)
                    { "btn_terminar", "Afronden" },
                    { "fim_obrigado", "Bedankt voor uw bezoek!" },
                    { "fim_texto", "We hopen dat u uw Lenço dos Namorados mooi vindt." },
                    { "fim_contagem", "Terug naar het begin over {0}..." },
                    { "fim_recomecar", "Opnieuw beginnen" },
                    { "btn_gerar_qr", "QR-code maken" },
                    // Passo Email (opcional)
                    { "aba_email", "E-mail" },
                    { "lbl_email", "Vul uw e-mailadres in om de kaart te ontvangen" },
                    { "email_exemplo", "naam@voorbeeld.nl" },
                    { "email_enviar", "Verzenden" },
                    { "email_invalido", "Dit e-mailadres lijkt niet juist. Controleer het alstublieft." },
                    { "email_a_enviar", "Bezig met verzenden..." },
                    { "email_enviado", "Kaart verzonden! Kijk in uw mailbox." },
                    { "email_erro", "Verzenden lukt nu niet. Probeer opnieuw of ga verder met de pijl." },
                    { "email_assunto", "Uw Lenço dos Namorados" },
                    { "email_corpo", "Hallo!\n\nIn de bijlage vindt u de kaart die u met de Lenço dos Namorados hebt gemaakt.\n\nBedankt voor uw bezoek!" },
                    { "frase_1", "Liefde voor altijd" },
                    { "frase_2", "Bewaard in het hart" },
                    { "frase_3", "Uit de Minho met liefde" },
                    { "frase_4", "Jij bent mijn schat" }
                }
            },
            { "es", new Dictionary<string, string>
                {
                    { "titulo_janela", "Lenço dos Namorados" },
                    { "aba_idioma", "Idioma" },
                    { "aba_modelo", "Modelo" },
                    { "aba_mensagem", "Mensaje" },
                    { "aba_previsualizacao", "Vista previa" },
                    { "aba_exportar", "Exportar" },
                    { "lbl_idioma", "Elige el idioma" },
                    { "idioma_com_nomes", "Con nombres" },   // opção: nomes por baixo das bandeiras
                    { "idioma_so_bandeiras", "Solo banderas" },
                    { "lbl_modelo", "Elige el modelo del pañuelo" },
                    { "lbl_previsualizacao", "Así queda tu pañuelo" },
                    { "lbl_exportar", "Guarda tu pañuelo" },
                    { "para", "Para:" },
                    { "de", "De:" },
                    { "mensagem", "Mensaje:" },
                    // Passos Modelo e Assinatura
                    { "aba_assinatura", "Firma" },
                    { "lbl_assinatura", "Firma tu pañuelo" },
                    { "formato_quadrado", "Cuadrado" },
                    { "formato_losango", "Rombo" },
                    { "figura_cima", "Figura arriba" },
                    { "figura_baixo", "Figura abajo" },
                    { "assin_teclado", "Teclado" },
                    { "assin_dedo", "Escribir con el dedo" },
                    { "assin_reta", "Recta" },
                    { "assin_inclinada", "Inclinada" },
                    { "btn_limpar", "Borrar todo" },
                    { "btn_concluir", "Terminar" },
                    { "assin_dica_dedo", "Escribe aquí tu nombre con el dedo" },
                    { "tecla_espaco", "Espacio" },
                    { "tecla_apagar", "Borrar" },
                    { "assin_vazia", "Escribe o dibuja primero tu nombre" },
                    // Passo Frase (frases PROVISÓRIAS: trocar pelas das clientes)
                    { "lbl_frase", "Elige una frase" },
                    // QR Code (servidor CrisHome)
                    { "qr_a_preparar", "Preparando su código QR…" },
                    { "qr_erro", "No se pudo crear el código QR. Compruebe la conexión a internet." },
                    { "btn_ok", "OK" },   // seta direita da Pré-visualização (curto: tem de caber na bolinha)
                    // Passo Grafismo
                    { "aba_grafismo", "Dibujo" },
                    { "lbl_grafismo", "Elige el dibujo del pañuelo" },
                    // Ecrã final (agradecimento)
                    { "btn_terminar", "Terminar" },
                    { "fim_obrigado", "¡Gracias por su visita!" },
                    { "fim_texto", "Esperamos que le guste su Lenço dos Namorados." },
                    { "fim_contagem", "Volviendo al inicio en {0}..." },
                    { "fim_recomecar", "Empezar de nuevo" },
                    { "btn_gerar_qr", "Generar código QR" },
                    // Passo Email (opcional)
                    { "aba_email", "Correo" },
                    { "lbl_email", "Escriba su correo para recibir la postal" },
                    { "email_exemplo", "nombre@ejemplo.es" },
                    { "email_enviar", "Enviar" },
                    { "email_invalido", "Este correo no parece correcto. Por favor, compruébelo." },
                    { "email_a_enviar", "Enviando..." },
                    { "email_enviado", "¡Postal enviada! Revise su bandeja de entrada." },
                    { "email_erro", "No se ha podido enviar ahora. Inténtelo de nuevo o continúe con la flecha." },
                    { "email_assunto", "Su Lenço dos Namorados" },
                    { "email_corpo", "¡Hola!\n\nAdjunta está la postal que ha creado con el Lenço dos Namorados.\n\n¡Gracias por su visita!" },
                    { "frase_1", "Amor para siempre" },
                    { "frase_2", "Guardado en el corazón" },
                    { "frase_3", "Desde el Minho con cariño" },
                    { "frase_4", "Eres mi tesoro" }
                }
            },
            { "en", new Dictionary<string, string>
                {
                    { "titulo_janela", "Lenço Namorar Portugal" },
                    { "aba_idioma", "Language" },
                    { "aba_modelo", "Design" },
                    { "aba_mensagem", "Message" },
                    { "aba_previsualizacao", "Preview" },
                    { "aba_exportar", "Export" },
                    { "lbl_idioma", "Choose your language" },
                    { "idioma_com_nomes", "With names" },   // opção: nomes por baixo das bandeiras
                    { "idioma_so_bandeiras", "Flags only" },
                    { "lbl_modelo", "Choose the shape of your Love handkerchief" },
                    { "lbl_previsualizacao", "Your Love handkerchief is ready!" },
                    { "lbl_exportar", "Save your Love handkerchief" },
                    { "para", "To:" },
                    { "de", "From:" },
                    { "mensagem", "Message:" },
                    // Passos Modelo e Assinatura
                    { "aba_assinatura", "Signature" },
                    { "lbl_assinatura", "What name would you like to embroider on your Love handkerchief?" },
                    { "formato_quadrado", "Square" },
                    { "formato_losango", "Diamond" },
                    { "figura_cima", "Figure on top" },
                    { "figura_baixo", "Figure at the bottom" },
                    { "assin_teclado", "Keyboard" },
                    { "assin_dedo", "Write with your finger" },
                    { "assin_reta", "Straight" },
                    { "assin_inclinada", "Slanted" },
                    { "btn_limpar", "Clear" },
                    { "btn_concluir", "Done" },
                    { "assin_dica_dedo", "Write your name here with your finger" },
                    { "tecla_espaco", "Space" },
                    { "tecla_apagar", "Delete" },
                    { "assin_vazia", "Write or draw your name first" },
                    // Passo Frase (frases PROVISÓRIAS: trocar pelas das clientes)
                    { "lbl_frase", "Choose your Love message" },
                    // QR Code (servidor CrisHome)
                    { "qr_a_preparar", "Preparing your QR code…" },
                    { "qr_erro", "The QR code could not be created. Please check the internet connection." },
                    { "qr_tentar", "Tap here to try again." },
                    { "btn_ok", "OK" },   // seta direita da Pré-visualização (curto: tem de caber na bolinha)
                    // Textos novos das clientes
                    { "qr_instrucao", "Scan the QR code with your phone’s camera to download your creation." },
                    { "email_consentimento", "I agree that Crishome may use my email address for the sole purpose of sending me the file of the Love Handkerchief I have just created." },
                    { "email_falta_consentimento", "To send, please tick the authorisation box first." },
                    { "fim_creditos", "App developed by EPATV students in partnership with Crishome." },
                    { "btn_equipa", "Meet the team" },
                    { "equipa_titulo", "Meet the team" },
                    { "equipa_lead", "Meet the team that made this app happen with dedication and professionalism." },
                    { "equipa_texto1", "App developed by EPATV students, Vila Verde, Portugal, in partnership with Crishome." },
                    { "equipa_texto2", "This project shows the value of collaboration between businesses and schools. Students put their learning into practice and help find a new way to share a Portuguese tradition." },
                    { "equipa_voltar", "Back" },
                    // Passo Grafismo
                    { "aba_grafismo", "Design" },
                    { "lbl_grafismo", "Choose the design for your Love handkerchief" },
                    // Ecrã final (agradecimento)
                    { "btn_terminar", "Finish" },
                    { "fim_obrigado", "Thank you for creating your love message with us!" },
                    { "fim_texto", "We hope you have enjoyed creating your Love Handkerchief and that you will take a little of the Minho traditions home with you." },
                    { "fim_contagem", "Returning to the start in {0}..." },
                    { "fim_recomecar", "Start again" },
                    { "btn_gerar_qr", "Generate QR code" },
                    // Passo Email (opcional)
                    { "aba_email", "Email" },
                    { "lbl_email", "Get your Love handkerchief by email" },
                    { "email_exemplo", "name@example.com" },
                    { "email_enviar", "Send" },
                    { "email_invalido", "This email doesn't look right. Please check it." },
                    { "email_a_enviar", "Sending..." },
                    { "email_enviado", "Postcard sent! Check your inbox." },
                    { "email_erro", "It couldn't be sent right now. Try again or continue with the arrow." },
                    { "email_assunto", "Your Love Handkerchief" },
                    { "email_corpo", "Hello!\n\nAttached is the Love Handkerchief you created.\n\nThank you for creating your love message with us!" },
                    { "frase_1", "Love forever" },
                    { "frase_2", "Kept in my heart" },
                    { "frase_3", "From Minho with love" },
                    { "frase_4", "You are my treasure" }
                }
            },
            { "et", new Dictionary<string, string>
                {
                    { "titulo_janela", "Lenço dos Namorados" },
                    { "aba_idioma", "Keel" },
                    { "aba_modelo", "Muster" },
                    { "aba_mensagem", "Sõnum" },
                    { "aba_previsualizacao", "Eelvaade" },
                    { "aba_exportar", "Ekspordi" },
                    { "lbl_idioma", "Vali keel" },
                    { "idioma_com_nomes", "Nimedega" },   // opção: nomes por baixo das bandeiras
                    { "idioma_so_bandeiras", "Ainult lipud" },
                    { "lbl_modelo", "Vali taskurätiku muster" },
                    { "lbl_previsualizacao", "Nii näeb su taskurätik välja" },
                    { "lbl_exportar", "Salvesta oma taskurätik" },
                    { "para", "Kellele:" },
                    { "de", "Kellelt:" },
                    { "mensagem", "Sõnum:" },
                    // Passos Modelo e Assinatura
                    { "aba_assinatura", "Allkiri" },
                    { "lbl_assinatura", "Allkirjasta oma taskurätik" },
                    { "formato_quadrado", "Ruut" },
                    { "formato_losango", "Romb" },
                    { "figura_cima", "Kujund üleval" },
                    { "figura_baixo", "Kujund all" },
                    { "assin_teclado", "Klaviatuur" },
                    { "assin_dedo", "Kirjuta sõrmega" },
                    { "assin_reta", "Sirge" },
                    { "assin_inclinada", "Kaldu" },
                    { "btn_limpar", "Tühjenda" },
                    { "btn_concluir", "Valmis" },
                    { "assin_dica_dedo", "Kirjuta siia sõrmega oma nimi" },
                    { "tecla_espaco", "Tühik" },
                    { "tecla_apagar", "Kustuta" },
                    { "assin_vazia", "Kirjuta või joonista kõigepealt oma nimi" },
                    // Passo Frase (frases PROVISÓRIAS: trocar pelas das clientes)
                    { "lbl_frase", "Vali lause" },
                    // QR Code (servidor CrisHome)
                    { "qr_a_preparar", "Teie QR-koodi valmistatakse ette…" },
                    { "qr_erro", "QR-koodi ei õnnestunud luua. Kontrollige internetiühendust." },
                    { "btn_ok", "OK" },   // seta direita da Pré-visualização (curto: tem de caber na bolinha)
                    // Passo Grafismo
                    { "aba_grafismo", "Muster" },
                    { "lbl_grafismo", "Vali taskurätiku kujundus" },
                    // Ecrã final (agradecimento)
                    { "btn_terminar", "Lõpeta" },
                    { "fim_obrigado", "Aitäh külastuse eest!" },
                    { "fim_texto", "Loodame, et teie Lenço dos Namorados meeldib teile." },
                    { "fim_contagem", "Tagasi algusesse {0} sekundi pärast..." },
                    { "fim_recomecar", "Alusta uuesti" },
                    { "btn_gerar_qr", "Loo QR-kood" },
                    // Passo Email (opcional)
                    { "aba_email", "E-post" },
                    { "lbl_email", "Sisestage oma e-post, et postkaart kätte saada" },
                    { "email_exemplo", "nimi@naide.ee" },
                    { "email_enviar", "Saada" },
                    { "email_invalido", "See e-posti aadress ei tundu õige. Palun kontrollige." },
                    { "email_a_enviar", "Saatmine..." },
                    { "email_enviado", "Postkaart saadetud! Vaadake oma postkasti." },
                    { "email_erro", "Praegu ei õnnestunud saata. Proovige uuesti või jätkake noolega." },
                    { "email_assunto", "Teie Lenço dos Namorados" },
                    { "email_corpo", "Tere!\n\nManuses on postkaart, mille lõite Lenço dos Namoradosega.\n\nAitäh külastuse eest!" },
                    { "frase_1", "Armastus igavesti" },
                    { "frase_2", "Hoitud südames" },
                    { "frase_3", "Minhost armastusega" },
                    { "frase_4", "Sa oled mu aare" }
                }
            },
            { "hi", new Dictionary<string, string>
                {
                    { "titulo_janela", "Lenço dos Namorados" },
                    { "aba_idioma", "भाषा" },
                    { "aba_modelo", "डिज़ाइन" },
                    { "aba_mensagem", "संदेश" },
                    { "aba_previsualizacao", "पूर्वावलोकन" },
                    { "aba_exportar", "निर्यात" },
                    { "lbl_idioma", "भाषा चुनें" },
                    { "idioma_com_nomes", "नामों के साथ" },   // opção: nomes por baixo das bandeiras
                    { "idioma_so_bandeiras", "केवल झंडे" },
                    { "lbl_modelo", "रूमाल का डिज़ाइन चुनें" },
                    { "lbl_previsualizacao", "आपका रूमाल ऐसा दिखेगा" },
                    { "lbl_exportar", "अपना रूमाल सहेजें" },
                    { "para", "किसके लिए:" },
                    { "de", "किसकी ओर से:" },
                    { "mensagem", "संदेश:" },
                    // Passos Modelo e Assinatura
                    { "aba_assinatura", "हस्ताक्षर" },
                    { "lbl_assinatura", "अपने रूमाल पर हस्ताक्षर करें" },
                    { "formato_quadrado", "वर्गाकार" },
                    { "formato_losango", "समचतुर्भुज" },
                    { "figura_cima", "चित्र ऊपर" },
                    { "figura_baixo", "चित्र नीचे" },
                    { "assin_teclado", "कीबोर्ड" },
                    { "assin_dedo", "उंगली से लिखें" },
                    { "assin_reta", "सीधा" },
                    { "assin_inclinada", "तिरछा" },
                    { "btn_limpar", "सब मिटाएँ" },
                    { "btn_concluir", "पूरा करें" },
                    { "assin_dica_dedo", "यहाँ उंगली से अपना नाम लिखें" },
                    { "tecla_espaco", "स्पेस" },
                    { "tecla_apagar", "मिटाएँ" },
                    { "assin_vazia", "पहले अपना नाम लिखें या बनाएँ" },
                    // Passo Frase (frases PROVISÓRIAS: trocar pelas das clientes)
                    { "lbl_frase", "एक वाक्य चुनें" },
                    // QR Code (servidor CrisHome)
                    { "qr_a_preparar", "आपका QR कोड तैयार हो रहा है…" },
                    { "qr_erro", "QR कोड नहीं बन सका। कृपया इंटरनेट कनेक्शन जाँचें।" },
                    { "btn_ok", "OK" },   // seta direita da Pré-visualização (curto: tem de caber na bolinha)
                    // Passo Grafismo
                    { "aba_grafismo", "डिज़ाइन" },
                    { "lbl_grafismo", "रूमाल का चित्र चुनें" },
                    // Ecrã final (agradecimento)
                    { "btn_terminar", "समाप्त करें" },
                    { "fim_obrigado", "आने के लिए धन्यवाद!" },
                    { "fim_texto", "हमें आशा है कि आपको अपना Lenço dos Namorados पसंद आएगा।" },
                    { "fim_contagem", "{0} सेकंड में शुरुआत पर लौट रहे हैं..." },
                    { "fim_recomecar", "फिर से शुरू करें" },
                    { "btn_gerar_qr", "QR कोड बनाएँ" },
                    // Passo Email (opcional)
                    { "aba_email", "ईमेल" },
                    { "lbl_email", "पोस्टकार्ड पाने के लिए अपना ईमेल लिखें" },
                    { "email_exemplo", "naam@udaharan.com" },
                    { "email_enviar", "भेजें" },
                    { "email_invalido", "यह ईमेल सही नहीं लगता। कृपया जाँच लें।" },
                    { "email_a_enviar", "भेजा जा रहा है..." },
                    { "email_enviado", "पोस्टकार्ड भेज दिया गया! अपना इनबॉक्स देखें।" },
                    { "email_erro", "अभी भेजा नहीं जा सका। फिर से कोशिश करें या तीर से आगे बढ़ें।" },
                    { "email_assunto", "आपका Lenço dos Namorados" },
                    { "email_corpo", "नमस्ते!\n\nसंलग्न है वह पोस्टकार्ड जो आपने Lenço dos Namorados के साथ बनाया।\n\nआने के लिए धन्यवाद!" },
                    { "frase_1", "हमेशा के लिए प्यार" },
                    { "frase_2", "दिल में बसा" },
                    { "frase_3", "मिन्हो से प्यार के साथ" },
                    { "frase_4", "तुम मेरा ख़ज़ाना हो" }
                }
            }
        };

        // Devolve o texto da chave no idioma atual.
        // Se faltar a tradução, usa o inglês (ou o português); se nem isso existir, mostra a própria chave
        // (assim nunca dá erro e vês logo qual o texto que falta).
        public static string T(string chave)
        {
            if (_textos.TryGetValue(Atual, out var tabela) && tabela.TryGetValue(chave, out var texto))
                return texto;

            // Texto novo ainda sem tradução: em inglês um turista percebe (melhor do que em português)
            if (Atual != "pt" && _textos["en"].TryGetValue(chave, out var textoEn))
                return textoEn;

            if (_textos["pt"].TryGetValue(chave, out var textoPt))
                return textoPt;

            return chave;
        }

        // Vale a pena mostrar a linha em inglês por baixo? Só se o texto de cima não for já inglês
        // (em inglês, ou numa língua em que este texto ainda não foi traduzido).
        public static bool MostrarIngles(string chave)
        {
            return Atual != "en" && T(chave) != TIngles(chave);
        }

        // O texto SEMPRE em inglês (para o subtítulo azul por baixo de cada título)
        public static string TIngles(string chave)
        {
            if (_textos["en"].TryGetValue(chave, out var texto)) return texto;
            return T(chave);
        }
    }
}
