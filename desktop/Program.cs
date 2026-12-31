using Microsoft.Web.WebView2.WinForms;
using Microsoft.Web.WebView2.Core;
using System.Text.Json;
class Studio : Form {
 [STAThread] static void Main(string[] args){
 Velopack.VelopackApp.Build().SetAutoApplyOnStartup(true).Run();
 ApplicationConfiguration.Initialize();
 using var mutex = new Mutex(true,"Local\\ProjetosDesktopWorkspace18",out bool first);
 if(!first)return;
 Application.Run(new Studio());
 }
 Studio(){
 Text="Meus projetos · "+Application.ProductVersion.Split('+')[0];BackColor=Color.FromArgb(23,23,23);MinimumSize=new Size(920,660);Size=new Size(1370,900);StartPosition=FormStartPosition.CenterScreen;
 var root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"ProjetosStudio");
 Directory.CreateDirectory(root);
 var file=Path.Combine(root,"projetos.json");var ui=Path.Combine(root,"index.html");
 var browser=new WebView2{Dock=DockStyle.Fill,DefaultBackgroundColor=BackColor};Controls.Add(browser);
 Shown+=async (_,_)=>{
 try{
 using(var source=typeof(Studio).Assembly.GetManifestResourceStream("ui.html"))
 using(var output=File.Create(ui))source.CopyTo(output);
 await browser.EnsureCoreWebView2Async(await CoreWebView2Environment.CreateAsync(null,Path.Combine(root,"WebView")));
 var web=browser.CoreWebView2;var url=new Uri(ui).AbsoluteUri;
 web.Settings.AreDevToolsEnabled=false;web.Settings.AreDefaultContextMenusEnabled=false;
 bool opened=false;web.NavigationStarting+=(_,e)=>{if(opened||e.Uri!=url)e.Cancel=true;else opened=true;};
 web.NewWindowRequested+=(_,e)=>e.Handled=true;
 web.DownloadStarting+=(_,e)=>{using var dlg=new SaveFileDialog{FileName=Path.GetFileName(e.ResultFilePath),Filter="Projeto JSON|*.json"};if(dlg.ShowDialog()==DialogResult.OK)e.ResultFilePath=dlg.FileName;else e.Cancel=true;};
 var storage = new LibraryWriter(file);
 bool ready = false, closing = false, allowClose = false;
 web.NavigationCompleted += (_, e) => ready = e.IsSuccess;
 web.WebMessageReceived += async (_, e) =>
 {
     if(e.Source != url) return;
     try
     {
         var msg = e.TryGetWebMessageAsString();
         if(msg == "editor-flushed" && closing)
         {
             await storage.Pending;
             allowClose = true;
             BeginInvoke(new Action(Close));
             return;
         }
         await storage.Enqueue(msg);
     }
     catch(Exception ex)
     {
         closing = false;
         browser.Enabled = true;
         MessageBox.Show("Falha ao salvar. Exporte uma cópia antes de sair. " + ex.Message);
     }
 };
 FormClosing += async (_, e) =>
 {
     if (allowClose || !ready) return;
     e.Cancel = true;
     if (closing) return;
     closing = true;
     try
     {
         browser.Enabled = false;
         var result = await web.ExecuteScriptAsync("(() => { flushEdits(); window.chrome.webview.postMessage('editor-flushed'); return true })()");
         if (result != "true" && !allowClose) throw new InvalidOperationException("Editor indisponível.");
     }
     catch (Exception ex)
     {
         if (allowClose) return;
         closing = false;
         browser.Enabled = true;
         if (MessageBox.Show(ex.Message + " Fechar sem confirmar a gravação?", "Projetos",
             MessageBoxButtons.YesNo) == DialogResult.Yes)
         {
             allowClose = true;
             Close();
         }
     }
 };
 var stored=File.Exists(file)?File.ReadAllText(file):"null";
 using var parsed=JsonDocument.Parse(stored);
 await web.AddScriptToExecuteOnDocumentCreatedAsync("if(location.href==="+JsonSerializer.Serialize(url)+"){window.desktopMode=true;window.desktopData=JSON.parse("+JsonSerializer.Serialize(stored)+");}");
 web.Settings.AreBrowserAcceleratorKeysEnabled=false;
 web.Navigate(url);
 _ = WatchReleases();
 }catch(Exception ex){MessageBox.Show(ex.Message);Close();}
 };
 }

 async Task WatchReleases()
 {
     while (!IsDisposed)
     {
         try
         {
             var source = new Velopack.Sources.GithubSource("https://github.com/guilhermeaqw/GameProjects", null, false);
             var manager = new Velopack.UpdateManager(source);
             if (!manager.IsInstalled) return;
             var update = await manager.CheckForUpdatesAsync();
             if (update != null)
             {
                 await manager.DownloadUpdatesAsync(update);
                 if (!IsDisposed) Text = "Meus projetos · atualização pronta para a próxima abertura";
                 return;
             }
         }
         catch (Exception ex)
         {
             System.Diagnostics.Trace.WriteLine(ex.Message);
         }
         await Task.Delay(TimeSpan.FromMinutes(15));
     }
 }
}
