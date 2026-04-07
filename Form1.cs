using System;
using System.IO;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Collections.Specialized;
using System.Drawing;
using System.Text;

namespace PDF_Comments_Extractor_App
{
    public partial class Form1 : Form
    {
        private const int MaxLogChars = 200_000; // limit to avoid unbounded memory growth
        private const string LogTimestampFormat = "yyyy-MM-dd HH:mm:ss";

        public Form1()
        {
            InitializeComponent();
            // wire up events
            btnBrowse.Click += BtnBrowse_Click;
            btnExtract.Click += BtnExtract_Click;
            btnOpenFile.Click += BtnOpenFile_Click;
            btnOpenFolder.Click += BtnOpenFolder_Click;
            btnCopyFile.Click += BtnCopyFile_Click;
            exitToolStripMenuItem.Click += ExitToolStripMenuItem_Click;

            // create spinner (animated GIF named spinner.gif next to exe if available)
            //pictureBoxSpinner = new PictureBox
            //{
                //Size = new Size(24, 24),
                //SizeMode = PictureBoxSizeMode.CenterImage,
                //Visible = false
            //};
            //try
            //{
                //var gifPath = Path.Combine(Application.StartupPath, "spinner.gif");
                //if (File.Exists(gifPath))
                    //pictureBoxSpinner.Image = Image.FromFile(gifPath);
            //}
            //catch
            //{
                // ignore image load errors
            //}

            // position next to progressBar1 if present; otherwise top-right
            //if (progressBar_Extract != null)
            //{
               // pictureBoxSpinner.Location = new Point(progressBar_Extract.Right + 8, progressBar_Extract.Top);
                //pictureBoxSpinner.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            //}
            //else
            //{
                //pictureBoxSpinner.Location = new Point(this.ClientSize.Width - 32, 8);
                //pictureBoxSpinner.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            //}
            //groupBox_FileLoader.Controls.Add(pictureBoxSpinner);
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void BtnBrowse_Click(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog();
            ofd.Filter = "PDF files (*.pdf)|*.pdf";
            ofd.CheckFileExists = true;
            ofd.Multiselect = false;
            if (ofd.ShowDialog(this) == DialogResult.OK)
            {
                textBox_FilePath.Text = ofd.FileName;
            }
        }

        private async void BtnExtract_Click(object? sender, EventArgs e)
        {
            var inputPath = textBox_FilePath.Text;
            if (string.IsNullOrWhiteSpace(inputPath) || !File.Exists(inputPath))
            {
                MessageBox.Show(this, "Please select a valid PDF file first.", "No input file", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // locate the external exe
            var exePath = FindPdfCommentExtractorExe();
            if (exePath == null || !File.Exists(exePath))
            {
                MessageBox.Show(this, "Could not find PDFCommentExtractor.exe in solution folder.", "Executable not found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // disable UI while running
            ToggleUiEnabled(false);
            // reset and show indeterminate progress while extractor runs
            if (progressBar_Extract != null)
            {
                progressBar_Extract.Value = 0;
                progressBar_Extract.Style = ProgressBarStyle.Marquee;
            }

            // clear previous log and show start message
            if (richTextBox_LogStream != null)
            {
                richTextBox_LogStream.Clear();
                AppendLog($"Starting extractor: {Path.GetFileName(exePath)} --input \"{inputPath}\"", false);
            }

            try
            {
                var outputPath = await RunExtractorProcessAsync(exePath, inputPath);
                if (!string.IsNullOrWhiteSpace(outputPath) && File.Exists(outputPath))
                {
                    textBox_OutputFile.Text = outputPath;
                }
                else
                {
                    // fallback: try same name with .xlsx next to input
                    var fallback = Path.ChangeExtension(inputPath, ".xlsx");
                    if (File.Exists(fallback))
                    {
                        textBox_OutputFile.Text = fallback;
                    }
                    else
                    {
                        // set whatever output the process wrote (might be empty)
                        textBox_OutputFile.Text = outputPath ?? string.Empty;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // show completed progress
                if (progressBar_Extract != null)
                {
                    progressBar_Extract.Style = ProgressBarStyle.Continuous;
                    try
                    {
                        progressBar_Extract.Value = progressBar_Extract.Maximum;
                    }
                    catch
                    {
                        // ignore if setting value fails for any reason
                    }
                }

                ToggleUiEnabled(true);
            }
        }

        private void AppendLog(string text, bool isError)
        {
            if (richTextBox_LogStream == null) return;
            if (richTextBox_LogStream.InvokeRequired)
            {
                richTextBox_LogStream.BeginInvoke(new Action(() => AppendLog(text, isError)));
                return;
            }

            // prefix message with timestamp and severity label
            var timestamp = DateTime.Now.ToString(LogTimestampFormat);
            var severity = isError ? "ERROR" : "INFO";
            var line = $"[{timestamp}] [{severity}] {text}{Environment.NewLine}";

            // append text with color
            var previousColor = richTextBox_LogStream.SelectionColor;
            richTextBox_LogStream.SelectionStart = richTextBox_LogStream.TextLength;
            richTextBox_LogStream.SelectionLength = 0;
            richTextBox_LogStream.SelectionColor = isError ? Color.Red : Color.Black;
            richTextBox_LogStream.AppendText(line);
            richTextBox_LogStream.SelectionColor = previousColor;
            richTextBox_LogStream.ScrollToCaret();

            // trim log if it grows too large
            if (richTextBox_LogStream.TextLength > MaxLogChars)
            {
                // remove oldest 50% of the log
                var removeCount = richTextBox_LogStream.TextLength / 2;
                richTextBox_LogStream.Select(0, removeCount);
                richTextBox_LogStream.SelectedText = "";
            }
        }

        private void ToggleUiEnabled(bool enabled)
        {
            btnBrowse.Enabled = enabled;
            btnExtract.Enabled = enabled;
            btnOpenFile.Enabled = enabled;
            btnOpenFolder.Enabled = enabled;
            btnCopyFile.Enabled = enabled;

            // show/hide spinner and set cursor
            //if (pictureBoxSpinner != null)
                //pictureBoxSpinner.Visible = !enabled;
            Cursor = enabled ? Cursors.Default : Cursors.WaitCursor;
        }

        private async Task<string?> RunExtractorProcessAsync(string exePath, string inputPath)
        {
            var processTimeout = TimeSpan.FromMinutes(2);
            var exeDir = Path.GetDirectoryName(exePath) ?? Environment.CurrentDirectory;
            // deterministic output path: same folder/name as input but with .xlsx
            var outputPath = Path.ChangeExtension(inputPath, ".xlsx");

            var psi = new ProcessStartInfo
            {
                FileName = exePath,
                // pass named arguments the extractor expects, include explicit output path
                Arguments = $"--input \"{inputPath}\" --output \"{outputPath}\"",
                WorkingDirectory = exeDir,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
            };

            using var proc = Process.Start(psi);
            if (proc == null)
                throw new InvalidOperationException("Failed to start extractor process.");

            var sbOut = new StringBuilder();
            var sbErr = new StringBuilder();

            // log start
            AppendLog($"Started process PID={proc.Id}", false);

            // handle data received events to stream logs in real-time
            proc.OutputDataReceived += (s, e) =>
            {
                if (e.Data == null) return;
                sbOut.AppendLine(e.Data);
                AppendLog(e.Data, false);
            };
            proc.ErrorDataReceived += (s, e) =>
            {
                if (e.Data == null) return;
                sbErr.AppendLine(e.Data);
                AppendLog(e.Data, true);
            };

            proc.BeginOutputReadLine();
            proc.BeginErrorReadLine();

            var waitTask = proc.WaitForExitAsync();

            // also poll for output file creation/stability in parallel (some extractors spawn children)
            var fileDetectedCts = new CancellationTokenSource();
            var token = fileDetectedCts.Token;
            var fileTask = Task.Run(async () =>
            {
                var lastSize = -1L;
                var stableCount = 0;
                var pollInterval = TimeSpan.FromMilliseconds(500);
                while (!token.IsCancellationRequested)
                {
                    try
                    {
                        if (File.Exists(outputPath))
                        {
                            var info = new FileInfo(outputPath);
                            var size = info.Length;
                            if (size == lastSize)
                            {
                                stableCount++;
                            }
                            else
                            {
                                stableCount = 0;
                                lastSize = size;
                            }

                            // require stability for two polls (~1s)
                            if (stableCount >= 2 && size > 0)
                            {
                                AppendLog($"Detected output file: {outputPath}", false);
                                return true;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // ignore IO issues briefly
                        AppendLog($"File check error: {ex.Message}", true);
                    }

                    await Task.Delay(pollInterval, token).ConfigureAwait(false);
                }

                return false;
            }, token);

            var completed = await Task.WhenAny(waitTask, fileTask, Task.Delay(processTimeout)).ConfigureAwait(false);
            if (completed == fileTask)
            {
                // file detected and stable
                fileDetectedCts.Cancel();
                // stop async readers
                try { proc.CancelOutputRead(); } catch { }
                try { proc.CancelErrorRead(); } catch { }
                AppendLog($"Returning early because output file detected: {outputPath}", false);
                if (File.Exists(outputPath))
                    return outputPath;
                // fallthrough if file somehow missing
            }
            else if (completed == waitTask)
            {
                // process exited normally within timeout
                fileDetectedCts.Cancel();
                // ensure waitTask completed
                await waitTask.ConfigureAwait(false);
            }
            else
            {
                // timeout
                AppendLog($"Process did not exit within {processTimeout.TotalSeconds} seconds — killing.", true);
                try
                {
                    proc.Kill(entireProcessTree: true);
                }
                catch (Exception ex)
                {
                    AppendLog($"Failed to kill process: {ex.Message}", true);
                }
                // wait briefly for exit
                try { await proc.WaitForExitAsync().ConfigureAwait(false); } catch { }
            }

            // stop async readers
            try { proc.CancelOutputRead(); } catch { }
            try { proc.CancelErrorRead(); } catch { }

            var stdOutFinal = sbOut.ToString();
            var stdErrFinal = sbErr.ToString();

            AppendLog($"Process exited (PID={proc.Id}) with code {proc.ExitCode}", proc.ExitCode != 0);

            if (proc.ExitCode != 0)
            {
                var message = string.IsNullOrWhiteSpace(stdErrFinal) ? "Extractor process failed." : stdErrFinal;
                throw new InvalidOperationException(message);
            }

            // primary: if extractor always writes to same path, return that
            if (File.Exists(outputPath))
                return outputPath;

            // fallback: try to find a path from stdout
            if (!string.IsNullOrWhiteSpace(stdOutFinal))
            {
                // look for first line that contains .xlsx
                using var sr = new StringReader(stdOutFinal);
                string? line;
                while ((line = sr.ReadLine()) != null)
                {
                    var trimmed = line.Trim();
                    if (trimmed.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase) && File.Exists(trimmed))
                        return trimmed;
                    // sometimes the process prints just the filename
                    if (trimmed.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
                    {
                        // try relative to exe working dir
                        var candidate = Path.Combine(exeDir, trimmed);
                        if (File.Exists(candidate))
                            return candidate;
                    }
                }

                // if stdout looks like a single path
                var single = stdOutFinal.Trim();
                if (single.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
                {
                    if (File.Exists(single)) return single;
                    var candidate = Path.Combine(exeDir, single);
                    if (File.Exists(candidate)) return candidate;
                }
            }

            return null;
        }

        private string? FindPdfCommentExtractorExe()
        {
            // walk up from application startup path to look for the exe in parent folders
            var dir = new DirectoryInfo(Application.StartupPath);
            for (int i = 0; i < 8 && dir != null; i++)
            {
                var candidate = Path.Combine(dir.FullName, "PDFCommentExtractor.exe");
                if (File.Exists(candidate))
                    return candidate;
                dir = dir.Parent;
            }
            // as a last resort, search current directory (non-recursive)
            var current = Path.Combine(Environment.CurrentDirectory, "PDFCommentExtractor.exe");
            if (File.Exists(current)) return current;
            return null;
        }

        private void BtnOpenFile_Click(object? sender, EventArgs e)
        {
            var path = textBox_OutputFile.Text;
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                MessageBox.Show(this, "Output file not found.", "Cannot open file", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var psi = new ProcessStartInfo(path) { UseShellExecute = true };
                Process.Start(psi);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Error opening file", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnOpenFolder_Click(object? sender, EventArgs e)
        {
            var path = textBox_OutputFile.Text;
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                MessageBox.Show(this, "Output file not found.", "Cannot open folder", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var args = $"/select,\"{path}\"";
                Process.Start(new ProcessStartInfo("explorer.exe", args) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Error opening folder", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCopyFile_Click(object? sender, EventArgs e)
        {
            var path = textBox_OutputFile.Text;
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                MessageBox.Show(this, "Output file not found.", "Cannot copy file", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var list = new System.Collections.Specialized.StringCollection();
                list.Add(path);
                Clipboard.SetFileDropList(list);
                MessageBox.Show(this, "File path copied to clipboard (as file).", "Copied", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Clipboard error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // openFileToolStripMenuItem handler removed

        private void ExitToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
