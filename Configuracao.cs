using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Xml;

namespace LencoDosNamorados
{
    // ============================================================
    //  CONFIGURAÇÃO BASE da aplicação (um sítio só para tudo).
    //
    //  Onde estão os valores:
    //   - App.config ................. os valores por defeito (vão para o GitHub)
    //   - Email.secreto.config ....... a conta de email, a senha e a chave do CrisHome
    //                                  (o Git ignora-o: NUNCA vai para o GitHub)
    //  Os valores do Email.secreto.config ganham aos do App.config.
    //
    //  Chaves principais:
    //   EmailAtivo         true/false -> mostra (ou salta) o passo "Receba por email"
    //   EmailServidor      ex.: smtp.gmail.com
    //   EmailPorta         ex.: 587
    //   EmailUtilizador    a conta que envia
    //   EmailSenha         a "palavra-passe de aplicação" (Gmail)
    //   EmailNomeRemetente o nome que aparece no email recebido
    //   CrisHomeChave      a chave do servidor do QR Code
    //
    //  Ligar/desligar o envio por email sem mexer em ficheiros: Ctrl+Shift+C no ecrã inicial.
    // ============================================================
    public static class Configuracao
    {
        public const string FICHEIRO_SECRETO = "Email.secreto.config";

        // O ficheiro secreto junto do programa (bin\Debug ou bin\Release)
        public static string CaminhoSecreto
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, FICHEIRO_SECRETO); }
        }

        public static string Texto(string chave, string padrao = "")
        {
            string valor = ConfigurationManager.AppSettings[chave];
            return string.IsNullOrWhiteSpace(valor) ? padrao : valor.Trim();
        }

        // "true", "sim", "1" ou "on" = ligado
        public static bool Ligado(string chave, bool padrao)
        {
            string valor = Texto(chave).ToLowerInvariant();
            if (valor.Length == 0) return padrao;
            return valor == "true" || valor == "sim" || valor == "1" || valor == "on";
        }

        // O passo do email está ligado? (por defeito sim)
        public static bool EmailAtivo
        {
            get { return Ligado("EmailAtivo", true); }
        }

        // ------------------------------------------------------------
        //  GUARDAR: escreve os valores no Email.secreto.config (cria-o se não existir)
        //  e volta a ler a configuração, para valer logo, sem reiniciar o programa.
        // ------------------------------------------------------------
        public static void Guardar(Dictionary<string, string> valores)
        {
            // Ainda não há ficheiro junto do programa? Se houver um na pasta do PROJETO
            // (2 pastas acima de bin\Debug), copia esse primeiro: assim a chave do CrisHome
            // não se perde (antes, o Ctrl+Shift+C criava um ficheiro novo SEM a chave).
            string doProjeto = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", FICHEIRO_SECRETO));
            if (!File.Exists(CaminhoSecreto) && File.Exists(doProjeto))
                File.Copy(doProjeto, CaminhoSecreto);

            XmlDocument doc = new XmlDocument();
            if (File.Exists(CaminhoSecreto))
                doc.Load(CaminhoSecreto);
            else
            {
                doc.AppendChild(doc.CreateXmlDeclaration("1.0", "utf-8", null));
                doc.AppendChild(doc.CreateComment(" Criado pelo Ctrl+Shift+C. NUNCA enviar para o GitHub. "));
                doc.AppendChild(doc.CreateElement("appSettings"));
            }

            XmlElement raiz = doc.DocumentElement;
            foreach (var par in valores)
            {
                // procura a linha <add key="..."/>; se não existir, cria-a
                XmlElement linha = null;
                foreach (XmlNode no in raiz.ChildNodes)
                {
                    XmlElement add = no as XmlElement;
                    if (add != null && add.Name == "add" && add.GetAttribute("key") == par.Key) { linha = add; break; }
                }
                if (linha == null)
                {
                    linha = doc.CreateElement("add");
                    linha.SetAttribute("key", par.Key);
                    raiz.AppendChild(linha);
                }
                linha.SetAttribute("value", par.Value ?? "");
            }

            doc.Save(CaminhoSecreto);
            ConfigurationManager.RefreshSection("appSettings");   // ler outra vez, já com os valores novos
        }
    }
}
