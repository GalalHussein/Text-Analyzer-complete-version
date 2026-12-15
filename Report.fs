namespace Analyzer

open System
open System.IO
open System.Text

[<AutoOpen>]
module Report =

    let formatSummary (r: AnalysisResult) : string =
        [ "===== Summary ====="
          sprintf "Characters (with spaces) : %d" r.CharCount
          sprintf "Characters (no spaces)   : %d" r.CharNoSpaces
          sprintf "Lines                    : %d" r.LineCount
          sprintf "Words                    : %d" r.WordCount
          sprintf "Unique words             : %d" r.UniqueWords
          sprintf "Sentences                : %d" r.SentenceCount
          sprintf "Paragraphs               : %d" r.ParagraphCount
          sprintf "Avg word length          : %.2f" r.AvgWordLength
          sprintf "Avg words / sentence     : %.2f" r.AvgWordsPerSentence
          sprintf "Longest word             : %s" r.LongestWord
          sprintf "Reading time (min)       : %.1f" r.ReadingMinutes ]
        |> String.concat Environment.NewLine

    let formatReport (r: AnalysisResult) : string =
        let sb = StringBuilder()
        sb.AppendLine(formatSummary r).AppendLine() |> ignore
        sb.AppendLine("===== Top words =====") |> ignore
        r.TopWords
        |> List.iteri (fun i (w, c) ->
            let pct = float c * 100.0 / float (max 1 r.WordCount)
            sb.AppendLine(sprintf "%2d. %-20s %5d  (%.1f%%)" (i + 1) w c pct) |> ignore)
        sb.ToString()

    let loadFile (path: string) : string = File.ReadAllText(path, Encoding.UTF8)

    let saveFile (path: string) (content: string) : unit =
        File.WriteAllText(path, content, UTF8Encoding(true))
