module Program

open System
open System.Drawing
open System.IO
open System.Windows.Forms
open Analyzer

let buildForm () : Form =
    let form =
        new Form(Text = "Text Analyzer (F#)", Width = 1150, Height = 720,
                 StartPosition = FormStartPosition.CenterScreen)

    // ---------- Toolbar ----------
    let toolbar =
        new FlowLayoutPanel(Dock = DockStyle.Top, Height = 46, Padding = Padding(6))
    let btnLoad = new Button(Text = "Load .txt file", AutoSize = true)
    let btnAnalyze = new Button(Text = "Analyze", AutoSize = true)
    let btnSave = new Button(Text = "Save report", AutoSize = true)
    let btnClear = new Button(Text = "Clear", AutoSize = true)
    let chkStop = new CheckBox(Text = "Ignore common words", AutoSize = true, Checked = true)
    let lblTop = new Label(Text = "Top N:", AutoSize = true, Margin = Padding(12, 8, 0, 0))
    let numTop = new NumericUpDown(Minimum = 1M, Maximum = 100M, Value = 10M, Width = 55)
    toolbar.Controls.AddRange([| btnLoad :> Control; btnAnalyze; btnSave; btnClear; chkStop; lblTop; numTop |])

    // ---------- Input (left) ----------
    let txt =
        new TextBox(Multiline = true, Dock = DockStyle.Fill, ScrollBars = ScrollBars.Vertical,
                    AcceptsReturn = true, Font = new Font("Consolas", 11.0f))

    // ---------- Results (right) ----------
    let stats =
        new TextBox(Multiline = true, ReadOnly = true, Dock = DockStyle.Top, Height = 270,
                    Font = new Font("Consolas", 10.0f), BackColor = SystemColors.Window)
    let list =
        new ListView(Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, GridLines = true,
                     Font = new Font("Segoe UI", 10.0f))
    list.Columns.Add("#", 40) |> ignore
    list.Columns.Add("Word", 150) |> ignore
    list.Columns.Add("Count", 70) |> ignore
    list.Columns.Add("%", 70) |> ignore
    list.Columns.Add("Frequency", 200) |> ignore

    let split = new SplitContainer(Dock = DockStyle.Fill, Orientation = Orientation.Vertical)
    split.Panel1.Controls.Add(txt)
    split.Panel2.Controls.Add(list)    // Fill control first,
    split.Panel2.Controls.Add(stats)   // then Top-docked control

    form.Controls.Add(split)
    form.Controls.Add(toolbar)

    let lastReport = ref ""

    // ---------- Actions ----------
    let runAnalysis () =
        let result = analyze txt.Text (int numTop.Value) chkStop.Checked
        lastReport.Value <- formatReport result
        stats.Text <- formatSummary result
        list.Items.Clear()
        let maxCount =
            match result.TopWords with
            | [] -> 1
            | l -> l |> List.map snd |> List.max
        result.TopWords
        |> List.iteri (fun i (w, c) ->
            let pct = float c * 100.0 / float (max 1 result.WordCount)
            let bar = System.String('█', max 1 (c * 20 / maxCount))
            let item = new ListViewItem([| string (i + 1); w; string c; sprintf "%.1f%%" pct; bar |])
            list.Items.Add(item) |> ignore)

    btnAnalyze.Click.Add(fun _ -> runAnalysis ())

    btnLoad.Click.Add(fun _ ->
        use dlg = new OpenFileDialog(Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*")
        if dlg.ShowDialog() = DialogResult.OK then
            try
                txt.Text <- loadFile dlg.FileName
                form.Text <- sprintf "Text Analyzer (F#) - %s" (Path.GetFileName dlg.FileName)
                runAnalysis ()
            with ex ->
                MessageBox.Show("Could not read file:\n" + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error) |> ignore)

    btnSave.Click.Add(fun _ ->
        if lastReport.Value = "" then
            MessageBox.Show("Analyze some text first.", "Nothing to save") |> ignore
        else
            use dlg = new SaveFileDialog(Filter = "Text files (*.txt)|*.txt", FileName = "report.txt")
            if dlg.ShowDialog() = DialogResult.OK then
                try saveFile dlg.FileName lastReport.Value
                with ex ->
                    MessageBox.Show("Could not save file:\n" + ex.Message, "Error") |> ignore)

    btnClear.Click.Add(fun _ ->
        txt.Clear()
        stats.Clear()
        list.Items.Clear()
        lastReport.Value <- ""
        form.Text <- "Text Analyzer (F#)")

    form.Load.Add(fun _ -> split.SplitterDistance <- form.ClientSize.Width / 2)
    form

[<EntryPoint; STAThread>]
let main _ =
    Application.EnableVisualStyles()
    Application.Run(buildForm ())
    0
