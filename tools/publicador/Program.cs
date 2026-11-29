using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

internal static class CloudSprintPublisher
{
    private const string Repository = "IsaacCosta23/Atividade_Cloud_2";
    private const string Remote = "https://github.com/IsaacCosta23/Atividade_Cloud_2.git";
    private const string OriginalProject = @"C:\Isaac PARA\02 Areas\FACULDADE\Cloud_Computing\Atividade_Cloud_2";
    private static readonly object Sync = new object();
    private static StreamWriter Log;
    private static string Project;
    private static string LogPath;
    private static readonly string[] StagePaths = {
        ".dockerignore", ".github", ".gitignore", "Dockerfile", "package.json", "server.js",
        "public", "test", "render.yaml", "README.md", "docs", "PUBLICAR.ps1", "tools/publicador"
    };

    private sealed class Result
    {
        public int Code;
        public string Output;
    }

    private static int Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        if (args.Length == 1 && args[0] == "--self-test") return SelfTest();
        int result = 1;
        try
        {
            Console.Title = "Publicar Cloud Sprint no GitHub";
            Write("PUBLICAR CLOUD SPRINT", ConsoleColor.Green);
            Write("Repositorio: " + Remote);
            Write("Autenticacao pelo Git Credential Manager e navegador, com suporte a MFA.");
            Write("Nenhuma senha ou token esta incluido neste executavel.\n");

            Project = ResolveProject();
            string logDirectory = Path.Combine(Project, "output", "publicacao");
            Directory.CreateDirectory(logDirectory);
            LogPath = Path.Combine(logDirectory, "publicacao-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".log");
            Log = new StreamWriter(LogPath, false, new UTF8Encoding(false)) { AutoFlush = true };
            Write("Pasta do projeto: " + Project);
            string git = FindTool("git.exe", @"C:\Program Files\Git\cmd\git.exe");
            string node = FindTool("node.exe", @"C:\Program Files\nodejs\node.exe");

            Write("\n[1/5] Conferindo o codigo e executando os testes...", ConsoleColor.Cyan);
            Result version = Run(node, new[] { "-p", "process.versions.node" }, true);
            int major;
            if (version.Code != 0 || !Int32.TryParse(version.Output.Trim().Split('.')[0], out major) || major < 24)
                throw new Exception("Instale Node.js 24 ou superior antes de publicar.");
            Checked(node, new[] { "--check", "server.js" });
            Checked(node, new[] { "--check", "public/app.js" });
            Checked(node, new[] { "--check", "public/board.js" });
            Checked(node, new[] { "--test", "test/board.test.js", "test/server.test.js" });

            Write("\n[2/5] Autenticando pelo navegador com Git Credential Manager...", ConsoleColor.Cyan);
            Result manager = Run(git, new[] { "credential-manager", "--version" }, true);
            if (manager.Code != 0) throw new Exception("Git Credential Manager nao foi encontrado. Use a instalacao oficial do Git for Windows com esse componente.");
            Write("Se abrir o navegador, entre como IsaacCosta23 e conclua a confirmacao/MFA solicitada pelo GitHub.");
            Interactive(git, BrowserGitArgs(new[] { "credential-manager", "github", "login", "--url", "https://github.com", "--username", "IsaacCosta23", "--browser" }));
            Result accounts = Run(git, new[] { "credential-manager", "github", "list" }, true);
            if (accounts.Code != 0 || !Regex.IsMatch(accounts.Output, @"\bIsaacCosta23\b", RegexOptions.IgnoreCase))
                throw new Exception("O Git Credential Manager nao confirmou a conta IsaacCosta23. Confira o login no navegador e execute novamente.");
            Write("Conta disponivel no Git Credential Manager: IsaacCosta23", ConsoleColor.Green);

            Write("\n[3/5] Conferindo o repositorio e preparando o commit...", ConsoleColor.Cyan);
            if (!Directory.Exists(Path.Combine(Project, ".git")) && !File.Exists(Path.Combine(Project, ".git")))
                Checked(git, new[] { "init", "-b", "main" });
            Result origin = Run(git, new[] { "remote", "get-url", "origin" }, true);
            if (origin.Code != 0) Checked(git, new[] { "remote", "add", "origin", Remote });
            else if (!IsExpectedRemote(origin.Output.Trim()))
                throw new Exception("A origem Git aponta para outro repositorio. A configuracao foi preservada. Verifique a pasta antes de continuar.");
            Result branch = Run(git, new[] { "symbolic-ref", "--short", "HEAD" }, true);
            if (branch.Code != 0 || branch.Output.Trim() != "main")
                throw new Exception("A branch atual nao e main. O programa nao trocou de branch automaticamente para proteger suas alteracoes.");
            Result staged = Run(git, new[] { "diff", "--cached", "--name-only" }, true);
            if (staged.Code != 0) throw new Exception("Nao foi possivel conferir a area de preparacao do Git.");
            foreach (string file in staged.Output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
                if (!IsAllowedFile(file)) throw new Exception("Ja existe um arquivo preparado fora do escopo do projeto: " + file + ". Revise o staging antes de executar novamente.");
            Checked(git, new[] { "config", "--local", "user.name", "Isaac Costa" });
            Checked(git, new[] { "config", "--local", "user.email", "267786826+IsaacCosta23@users.noreply.github.com" });
            List<string> add = new List<string> { "add", "--" };
            add.AddRange(StagePaths.Where(p => File.Exists(Path.Combine(Project, p)) || Directory.Exists(Path.Combine(Project, p))));
            Checked(git, add.ToArray());
            Result diff = Run(git, new[] { "diff", "--cached", "--quiet" }, true);
            if (diff.Code == 1) Checked(git, new[] { "commit", "-m", "Implementa Cloud Sprint com Docker, testes e pipeline para Render" });
            else if (diff.Code == 0) Write("Nenhuma alteracao nova para criar commit. Conferindo o envio existente.");
            else throw new Exception("Nao foi possivel conferir as alteracoes para o commit.");

            Write("\n[4/5] Enviando para a main...", ConsoleColor.Cyan);
            Result pushed = Run(git, BrowserGitArgs(new[] { "push", "-u", "origin", "main" }));
            if (pushed.Code != 0 && IsAuthenticationFailure(pushed.Output))
            {
                Write("A credencial existente foi recusada. Conclua uma nova autorizacao no navegador.", ConsoleColor.Yellow);
                Interactive(git, BrowserGitArgs(new[] { "credential-manager", "github", "login", "--url", "https://github.com", "--username", "IsaacCosta23", "--browser", "--force" }));
                pushed = Run(git, BrowserGitArgs(new[] { "push", "-u", "origin", "main" }));
            }
            if (pushed.Code != 0) throw new Exception("O push foi recusado. Leia a mensagem acima e envie o log. O historico remoto nao foi sobrescrito.");

            Write("\n[5/5] Confirmando o commit no GitHub...", ConsoleColor.Cyan);
            Result local = Run(git, new[] { "rev-parse", "HEAD" }, true);
            Result remote = Run(git, BrowserGitArgs(new[] { "ls-remote", "--heads", "origin", "refs/heads/main" }), true);
            string remoteSha = ExtractRemoteSha(remote.Output);
            if (local.Code != 0 || remote.Code != 0 || local.Output.Trim() != remoteSha)
                throw new Exception("O push terminou, mas nao foi possivel confirmar o mesmo SHA no GitHub. Confira a branch main e envie o log para verificacao.");
            Write("\nCOMMIT PUBLICADO E CONFIRMADO", ConsoleColor.Green);
            Write("SHA: " + local.Output.Trim());
            Write("https://github.com/" + Repository + "/actions");
            Write("A execucao do Actions ainda precisa terminar. O deploy no Render e uma etapa separada.");
            try { Process.Start(new ProcessStartInfo("https://github.com/" + Repository + "/actions") { UseShellExecute = true }); } catch { }
            result = 0;
        }
        catch (Exception error)
        {
            Write("\nPUBLICACAO INTERROMPIDA", ConsoleColor.Red);
            Write(error.Message, ConsoleColor.Yellow);
            Write("Nenhum push forcado ou exclusao de arquivos foi realizado.");
        }
        finally
        {
            if (!String.IsNullOrEmpty(LogPath)) Write("\nLog desta execucao: " + LogPath);
            if (Log != null) { Log.Dispose(); Log = null; }
            Write("\nPressione ENTER para fechar esta janela.");
            if (!Console.IsInputRedirected) Console.ReadLine();
        }
        return result;
    }

    private static void Write(string value, ConsoleColor color = ConsoleColor.Gray)
    {
        lock (Sync)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(value);
            Console.ResetColor();
            if (Log != null) Log.WriteLine(value);
        }
    }

    private static string FindTool(string name, string knownPath)
    {
        if (File.Exists(knownPath)) return knownPath;
        foreach (string folder in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator))
        {
            try
            {
                string file = Path.Combine(Environment.ExpandEnvironmentVariables(folder.Trim().Trim('"')), name);
                if (File.Exists(file)) return file;
            }
            catch (ArgumentException) { }
        }
        throw new Exception("Programa necessario nao encontrado: " + name + ". Instale a versao oficial e abra novamente este executavel.");
    }

    private static string[] BrowserGitArgs(string[] command)
    {
        // Sobrescritas somente para este processo. Nao altera os helpers globais de outros projetos.
        return new[] {
            "-c", "credential.helper=", "-c", "credential.helper=manager",
            "-c", "credential.https://github.com.helper=", "-c", "credential.https://github.com.helper=manager",
            "-c", "credential.https://github.com.username=IsaacCosta23",
            "-c", "credential.gitHubAuthModes=browser", "-c", "credential.interactive=true",
            "-c", "credential.guiPrompt=true"
        }.Concat(command).ToArray();
    }

    private static bool IsAuthenticationFailure(string output)
    {
        return Regex.IsMatch(output, "authentication failed|invalid username|invalid.*token|error: (401|403)|returned error: (401|403)|without.*workflow.*scope", RegexOptions.IgnoreCase);
    }

    private static string ExtractRemoteSha(string output)
    {
        Match match = Regex.Match(output, @"^([a-f0-9]{40})\s+refs/heads/main\s*$", RegexOptions.IgnoreCase | RegexOptions.Multiline);
        return match.Success ? match.Groups[1].Value : "";
    }

    private static void ConfigureBrowserEnvironment(ProcessStartInfo info)
    {
        info.EnvironmentVariables["GCM_GITHUB_AUTHMODES"] = "browser";
        info.EnvironmentVariables["GCM_INTERACTIVE"] = "true";
        info.EnvironmentVariables["GCM_TRACE_SECRETS"] = "false";
    }

    private static Result Run(string program, string[] args, bool quiet = false)
    {
        StringBuilder output = new StringBuilder();
        ProcessStartInfo info = new ProcessStartInfo(program, String.Join(" ", args.Select(Quote))) {
            WorkingDirectory = Project, UseShellExecute = false, CreateNoWindow = true,
            RedirectStandardOutput = true, RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8, StandardErrorEncoding = Encoding.UTF8
        };
        ConfigureBrowserEnvironment(info);
        using (Process process = new Process { StartInfo = info })
        {
            DataReceivedEventHandler received = delegate(object sender, DataReceivedEventArgs e) {
                if (e.Data == null) return;
                lock (Sync) { output.AppendLine(e.Data); if (!quiet) Write(e.Data); }
            };
            process.OutputDataReceived += received;
            process.ErrorDataReceived += received;
            process.Start(); process.BeginOutputReadLine(); process.BeginErrorReadLine(); process.WaitForExit();
            return new Result { Code = process.ExitCode, Output = output.ToString() };
        }
    }

    private static void Checked(string program, string[] args)
    {
        Result result = Run(program, args);
        if (result.Code != 0) throw new Exception("O comando " + Path.GetFileName(program) + " " + args[0] + " falhou (codigo " + result.Code + "). Leia a mensagem acima. O historico remoto nao foi sobrescrito.");
    }

    private static void Interactive(string program, string[] args)
    {
        ProcessStartInfo info = new ProcessStartInfo(program, String.Join(" ", args.Select(Quote))) { WorkingDirectory = Project, UseShellExecute = false };
        ConfigureBrowserEnvironment(info);
        using (Process process = Process.Start(info))
        {
            process.WaitForExit();
            if (process.ExitCode != 0) throw new Exception("A autenticacao/autorizacao do GitHub nao foi concluida. Execute novamente quando estiver pronto.");
        }
    }

    // Quoting dos argumentos conforme o parser do Windows, incluindo espacos, aspas e barras finais.
    private static string Quote(string value)
    {
        if (value.Length > 0 && !value.Any(ch => Char.IsWhiteSpace(ch) || ch == '"')) return value;
        StringBuilder result = new StringBuilder("\"");
        int slashes = 0;
        foreach (char ch in value)
        {
            if (ch == '\\') { slashes++; continue; }
            if (ch == '"') { result.Append('\\', slashes * 2 + 1); result.Append(ch); }
            else { result.Append('\\', slashes); result.Append(ch); }
            slashes = 0;
        }
        result.Append('\\', slashes * 2); result.Append('"');
        return result.ToString();
    }

    private static bool IsExpectedRemote(string value)
    {
        return String.Equals(value.TrimEnd('/'), Remote, StringComparison.OrdinalIgnoreCase)
            || String.Equals(value.TrimEnd('/'), Remote.Substring(0, Remote.Length - 4), StringComparison.OrdinalIgnoreCase)
            || String.Equals(value, "git@github.com:" + Repository + ".git", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsAllowedFile(string value)
    {
        return StagePaths.Any(p => value == p || value.StartsWith(p + "/", StringComparison.Ordinal));
    }

    private static bool IsProject(string folder)
    {
        return Directory.Exists(folder) && File.Exists(Path.Combine(folder, "package.json"))
            && File.Exists(Path.Combine(folder, "server.js")) && File.Exists(Path.Combine(folder, "render.yaml"))
            && File.Exists(Path.Combine(folder, "test", "board.test.js"))
            && Regex.IsMatch(File.ReadAllText(Path.Combine(folder, "package.json")), "\"name\"\\s*:\\s*\"cloud-sprint\"");
    }

    private static ZipArchive OpenPayload()
    {
        Stream resource = Assembly.GetExecutingAssembly().GetManifestResourceStream("CloudSprint.Project.zip");
        if (resource == null) throw new Exception("O pacote interno do projeto nao foi encontrado.");
        return new ZipArchive(resource, ZipArchiveMode.Read);
    }

    private static string ResolveProject()
    {
        string executableFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        foreach (string folder in new[] { executableFolder, OriginalProject, Environment.CurrentDirectory })
            if (IsProject(folder)) return Path.GetFullPath(folder);
        string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
        if (String.IsNullOrEmpty(desktop)) desktop = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string target = Path.Combine(desktop, "Cloud_Sprint_Atividade_2");
        if (Directory.Exists(target))
        {
            if (IsProject(target)) return target;
            target += "_" + Guid.NewGuid().ToString("N").Substring(0, 8);
        }
        Directory.CreateDirectory(target);
        using (ZipArchive archive = OpenPayload())
        {
            foreach (ZipArchiveEntry entry in archive.Entries)
            {
                string destination = Path.GetFullPath(Path.Combine(target, entry.FullName.Replace('/', Path.DirectorySeparatorChar)));
                string prefix = Path.GetFullPath(target).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
                if (!destination.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) throw new Exception("Caminho invalido no pacote interno.");
                Directory.CreateDirectory(Path.GetDirectoryName(destination));
                using (Stream input = entry.Open())
                using (FileStream output = new FileStream(destination, FileMode.CreateNew)) input.CopyTo(output);
            }
        }
        Write("Projeto extraido em: " + target);
        return target;
    }

    private static int SelfTest()
    {
        try
        {
            if (Quote("a b") != "\"a b\"" || Quote("") != "\"\"" || Quote("plain") != "plain")
                throw new Exception("Falha no quoting dos argumentos.");
            if (!IsExpectedRemote(Remote) || IsExpectedRemote("https://github.com/outro/repositorio.git"))
                throw new Exception("Falha na verificacao do repositorio.");
            if (!IsAllowedFile(".github/workflows/ci.yml") || IsAllowedFile(".env") || IsAllowedFile("output/arquivo.exe"))
                throw new Exception("Falha na selecao de arquivos.");
            string sampleSha = new String('a', 40);
            if (ExtractRemoteSha(sampleSha + "\trefs/heads/main\r\n") != sampleSha || ExtractRemoteSha("invalid") != "")
                throw new Exception("Falha na verificacao do SHA remoto.");
            string[] authArgs = BrowserGitArgs(new[] { "push", "-u", "origin", "main" });
            if (!authArgs.Contains("credential.gitHubAuthModes=browser") || !authArgs.Contains("credential.https://github.com.helper=manager") || authArgs.Any(a => a.Contains("gh auth")))
                throw new Exception("Falha na selecao do modo de autenticacao.");
            using (ZipArchive archive = OpenPayload())
            {
                foreach (string name in new[] { "package.json", "server.js", "Dockerfile", "render.yaml", ".github/workflows/ci.yml", "public/app.js", "test/board.test.js" })
                    if (archive.GetEntry(name) == null) throw new Exception("Arquivo interno ausente: " + name);
                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    if (entry.FullName.Contains("..") || entry.FullName.StartsWith("/") || entry.FullName.Contains(":")) throw new Exception("Caminho interno invalido.");
                    using (Stream input = entry.Open()) { byte[] block = new byte[8192]; while (input.Read(block, 0, block.Length) > 0) { } }
                }
                Console.WriteLine("SELF-TEST OK: pacote interno, argumentos, origem Git, arquivos, SHA remoto e autenticacao browser/GCM.");
                Console.WriteLine("Arquivos no pacote: " + archive.Entries.Count);
                Console.WriteLine("Nenhuma autenticacao, commit ou publicacao foi executada neste teste.");
            }
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error.Message); return 1; }
    }
}
